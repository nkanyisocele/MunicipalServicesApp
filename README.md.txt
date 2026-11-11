# Municipal Services Portal — POE Part 3

A C# Windows Forms desktop application built in Visual Studio 2022 to help South African citizens report municipal issues, discover local community events, and track real-time service request statuses.

---

## 1. How to Compile and Run the Project

* **Prerequisites:** Windows 10/11 and Microsoft Visual Studio 2022 with the **.NET Desktop Development** workload.
* **Execution:** Clone the repository, open `MunicipalServicesApp.sln`, clean and build the solution (`Ctrl + Shift + B`), and launch the app (`F5`). From the Main Menu, click **Check Service** to access the Part 3 Service Request Status dashboard.

---

## 2. Implementation Report: Data Structures

* **Binary Search Tree (`ServiceRequestTree.cs`):** Indexes service requests by unique integer `RequestId` for $\mathcal{O}(\log n)$ average lookup times.
* **Priority Max-Heap (`PriorityHeap.cs`):** Orders active requests by urgency (1–10) using `UpHeap` swaps so critical failures bubble up to the root.
* **Adjacency List Graph (`MunicipalGraph.cs`):** Models interconnected municipal wards, utilizing Breadth-First Search (`GetImpactZoneBFS`) to trace downstream service disruptions.

---

## 3. Project Completion Report

* **Parts 1–3 Overview:** Covers foundational intake forms, event discovery via `SortedDictionary`/`Queue`/`HashSet` collections, and real-time status tracking via custom trees, heaps, and graphs.
* **Challenges & Solutions:** Resolved `.Designer.cs` event crashes by auditing handlers and modal transitions (`ShowDialog()`); fixed static initialization scope by converting helper methods to `private static void`; and preserved heap ordering during UI rendering by cloning heap collections.
* **Key Learnings:** Translated theoretical Big-O complexities into working C# and decoupled backend structures from Windows Forms UI code.

---

## 4. Technology Recommendations

1. **Persistent Relational Database (PostgreSQL / SQL Server):** Integrate Entity Framework Core for permanent data storage and transactional integrity.
2. **Cloud API & Notification Service (Microsoft Azure):** Move heap/graph processing to Azure Functions and Azure Notification Hubs to push real-time alerts to affected wards.

---

## 5. Updates Based on Lecturer Feedback (Part 2 to Part 3)

* **Eliminated Compilation Errors:** Removed orphaned event handler bindings in `LocalEventsForm.Designer.cs` for a clean, zero-error build.
* **Stabilized Navigation:** Refactored `Form1.cs` button clicks using `Hide()`, `ShowDialog()`, and `Show()` to fix focus issues and overlapping instances.
* **Completed Integration:** Linked the Main Menu **Check Service** button directly to `TrackStatusForm` and connected UI controls to custom data structures.
* **Cleaned Repository:** Removed unused forms (`ServiceStatusForm.cs`) and consolidated custom structures into a `Structures` namespace.

---

## 6. Academic References

* Goodrich, M.T., Tamassia, R. & Goldwasser, M.H. 2014. *Data Structures and Algorithms in Java*. 6th ed. Hoboken: John Wiley & Sons.
* Malik, D.S. 2011. *C++ Programming: From Problem Analysis to Program Design*. 5th ed. Boston: Cengage Learning.
* Schildt, H. 2022. *C# 12.0: The Complete Reference*. New York: McGraw-Hill.
