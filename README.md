# TextBackwardsWriter

A simple C# utility for Windows designed to manipulate text input, offering two main functionalities: reversing the order of words in a sentence or reversing the characters within each word. The application includes a clear function to reset the output buffer.

## Features

* **Word Order Reversal:** Reverses the sequence of words in a given input string (e.g., "Hello world" becomes "world Hello").
* **Character Reversal:** Reverses the characters within each word (e.g., "Hello world" becomes "olleH dlrow").
* **Flush Functionality:** A dedicated "Flush" button (or equivalent command) to clear the accumulated text output.

## Getting Started

### Prerequisites

* [.NET SDK](https://dotnet.microsoft.com/download) (Version 8.0 or later)
* A C# compatible IDE (Visual Studio, VS Code, JetBrains Rider, etc.)

### Installation and Setup

1.  **Clone the Repository:**
    ```powershell
    git clone [https://github.com/gss9505/TextBackwardsWriter.git](https://github.com/gss9505/TextBackwardsWriter.git)
    ```

2.  **Open the .sln file in Visual Studio 2022/2026:**

3.  **Press Ctrl+F5 to run the application**

## Usage

The application is typically used by feeding it a sequence of strings. The output will be accumulated based on the currently selected reversal mode.

### Available Modes

| Mode | Description | Example |
| :--- | :--- | :--- |
| **Reverse Wording** | Reverses the order of words in the input. | `Enter: "one two three"` -> `Output: "three two one"` |
| **Reverse Text** | Reverses the characters of each word. | `Enter: "code test"` -> `Output: "edoc tset"` |

### Key Actions

| Action | Description | Command/Button |
| :--- | :--- | :--- |
| **Input** | Submits a new line of text to be processed. | `[Input Field]` + `[Submit Button]` |
| **Flush** | Clears the entire current output and resets the buffer. | `[Flush Button]` |

## License

This project is licensed under the MIT License - see the [LICENSE.md](LICENSE.md) file for details.

[Your Name/Username] – [@YourTwitterHandle] – [your.email@example.com]

Project Link: [https://github.com/YourUsername/TextBackwardsWriter](https://github.com/YourUsername/TextBackwardsWriter)
