# Application Documentation: Municipal Services Portal

## 1. Technical Framework & System Requirements
- **Development Environment:** Microsoft Visual Studio 2022
- **Language & Framework:** C# / .NET Framework 4.7.2+
- **Application Architecture:** Windows Forms Desktop UI 

## 2. Compilation & Setup Instructions
1. Extract the project ZIP folder onto a local directory.
2. Launch Visual Studio and select "Open a project or solution".
3. Navigate into your workspace and select the `MunicipalServicesApp.sln` solution file.
4. Ensure the build configuration dropdown at the top is set to `Debug` and `Any CPU`.
5. Press `F5` or click the green 'Start' button to automatically restore dependencies, compile packages, and launch the application interface.

## 3. Comprehensive End-User Guide
### Opening the Application
Upon startup, the user is presented with a centralized "Municipal Services Portal" dashboard.

### Logging a Infrastructure Issue
1. Click the **Report an Issue** button to access the reporting canvas.
2. Enter the absolute physical address of the infrastructural fault inside the **Location / Address** text block.
3. Click the **Category** dropdown box to choose the appropriate municipal department (e.g., Water & Sanitation, Electricity).
4. Provide technical observations regarding the problem within the **Description** box.
5. Click **Attach Image/Document** to load an attachment from local storage.
6. Click **Submit Issue** to validate form contents, commit data to the backend storage tracking engine, and automatically register a unique tracking sequence on the live dashboard pane.
