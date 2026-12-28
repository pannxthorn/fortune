// Release builds on Windows would otherwise open an empty console window next to the app.
#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

fn main() {
    fortune_lib::run();
}
