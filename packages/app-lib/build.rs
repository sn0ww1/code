use std::ffi::OsString;
use std::path::PathBuf;
use std::process::{Command, exit};
use std::{env, fs};

fn main() {
    println!("cargo::rerun-if-changed=.env");
    println!("cargo::rerun-if-changed=java/gradle");
    println!("cargo::rerun-if-changed=java/src");
    println!("cargo::rerun-if-changed=java/build.gradle.kts");
    println!("cargo::rerun-if-changed=java/settings.gradle.kts");
    println!("cargo::rerun-if-changed=java/gradle.properties");

    set_env();
    build_java_jars();
}

fn set_env() {
    for (var_name, var_value) in
        dotenvy::dotenv_iter().into_iter().flatten().flatten()
    {
        if var_name == "DATABASE_URL" {
            // The sqlx database URL is a build-time detail that should not be exposed to the crate
            continue;
        }

        println!("cargo::rustc-env={var_name}={var_value}");
    }
}

fn build_java_jars() {
    let out_dir =
        dunce::canonicalize(PathBuf::from(env::var_os("OUT_DIR").unwrap()))
            .unwrap();

    println!(
        "cargo::rustc-env=JAVA_JARS_DIR={}",
        out_dir.join("java/libs").display()
    );

    let gradle_path = fs::canonicalize(
        #[cfg(target_os = "windows")]
        "java\\gradlew.bat",
        #[cfg(not(target_os = "windows"))]
        "java/gradlew",
    )
    .unwrap();

    let mut build_dir_str = OsString::from("-Dorg.gradle.project.buildDir=");
    build_dir_str.push(out_dir.join("java"));
    let mut command = Command::new(gradle_path);
    command
        .arg(build_dir_str)
        .arg("build")
        .arg("--no-daemon")
        .arg("--console=rich")
        .current_dir(dunce::canonicalize("java").unwrap());
    configure_gradle_environment(&mut command);
    let exit_status = command
        .status()
        .expect("Failed to wait on Gradle build");

    if !exit_status.success() {
        println!("cargo::error=Gradle build failed with {exit_status}");
        exit(exit_status.code().unwrap_or(1));
    }
}

/// Make Gradle use the same locally installed JDK and cache that are available
/// to the developer's interactive shell. Cargo build scripts can be launched by
/// IDEs or package managers that do not export JAVA_HOME / GRADLE_USER_HOME.
fn configure_gradle_environment(command: &mut Command) {
    if env::var_os("JAVA_HOME").is_none() {
        if let Some(java_home) = find_java_home() {
            command.env("JAVA_HOME", java_home);
        }
    }

    if env::var_os("GRADLE_USER_HOME").is_none() {
        // Prefer an existing non-profile cache when present. This also avoids
        // Windows process-argument-file issues on systems with non-ASCII user
        // profile paths. Otherwise keep Gradle's normal default behavior.
        let preferred = PathBuf::from(r"C:\GradleHome");
        if preferred.is_dir() {
            command.env("GRADLE_USER_HOME", preferred);
        }
    }
}

fn find_java_home() -> Option<PathBuf> {
    let path = env::var_os("PATH")?;
    for directory in env::split_paths(&path) {
        let java_exe = directory.join(if cfg!(windows) { "java.exe" } else { "java" });
        if java_exe.is_file()
            && directory.file_name().is_some_and(|name| name.eq_ignore_ascii_case("bin"))
        {
            if let Some(home) = directory.parent() {
                return Some(home.to_path_buf());
            }
        }
    }
    None
}

