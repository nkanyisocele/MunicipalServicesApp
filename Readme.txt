========================================================================
                  MUNICIPAL SERVICES PORTAL — PART 2
========================================================================

Welcome to the Municipal Services Portal. This desktop application is 
built using C# and Windows Forms in Visual Studio 2022. It helps South 
African citizens report municipal issues and stay updated with local 
events and announcements.

------------------------------------------------------------------------
1. CORE FEATURES
------------------------------------------------------------------------
* Report Issues (Part 1): 
  Citizens can log service requests, choose categories like Water & 
  Sanitation, add descriptions, and upload documents.

* Urgent Announcements (New): 
  A live bulletin bar at the top displays critical municipal alerts 
  (such as burst pipes or traffic diversions) instantly.

* Local Events Calendar (New): 
  Displays scheduled community events and maintenance notices in a 
  clear table automatically sorted by date.

* Search & Filter System (New): 
  Users can filter the event timeline by specific categories or 
  exact calendar dates.

* Smart Recommendation Engine (New): 
  The system tracks search history patterns and automatically suggests 
  upcoming events tailored to user interests.


------------------------------------------------------------------------
2. DATA STRUCTURES IMPLEMENTED
------------------------------------------------------------------------
To maximize performance, this application relies on specific collection 
components from the .NET Framework:

* SortedDictionary<DateTime, List<LocalEvent>>
  Purpose: Automatically organizes all municipal events chronologically 
  by date.

* Queue<LocalEvent>
  Purpose: Handles flash emergency notifications using a strict 
  First-In, First-Out (FIFO) pipeline to show alerts in sequence.

* HashSet<string>
  Purpose: Filters out duplicates instantly to create a unique list 
  of categories for the search dropdown menus.


------------------------------------------------------------------------
3. HOW TO RUN THE PROJECT
------------------------------------------------------------------------
1. Open Visual Studio 2022.
2. Select "Open a project or solution" and choose the 
   'MunicipalServicesApp.sln' file.
3. Press Ctrl + Shift + B to build and compile the project files.
4. Press F5 or click the green "Start" play arrow at the top of the 
   interface to launch the active desktop application.
5. Click the "Local Events And Announcements" button on the main 
   dashboard menu to explore the Part 2 features.


------------------------------------------------------------------------
4. ACADEMIC REFERENCES 
------------------------------------------------------------------------
Goodrich, M.T., Tamassia, R. & Goldwasser, M.H. 2014. Data Structures 
and Algorithms in Java. 6th ed. Hoboken: John Wiley & Sons.

Malik, D.S. 2011. C++ Programming: From Problem Analysis to Program 
Design. 5th ed. Boston: Cengage Learning.

Schildt, H. 2022. C# 12.0: The Complete Reference. New York: 
McGraw-Hill.

========================================================================
