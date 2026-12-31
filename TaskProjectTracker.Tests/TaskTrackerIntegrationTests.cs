using TaskProjectTracker;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TaskProjectTracker.Tests;

[TestClass]
public class TaskTrackerIntegrationTests
{
    private string _tempFolder = null!;
    private string _dataFile = null!;
    private string _logFile = null!;

    [TestInitialize]
    public void Setup()
    {
        _tempFolder = Path.Combine(Path.GetTempPath(), "TaskTrackerIntegration", Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempFolder);
        _dataFile = Path.Combine(_tempFolder, "tasks.json");
        _logFile = Path.Combine(_tempFolder, "activity.log");
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_tempFolder)) Directory.Delete(_tempFolder, true);
    }

    [TestMethod]
    public void CreateAndUpdateTask_PersistsAfterRepositoryIsReopened()
    {
        var firstRepository = new JsonTaskRepository(_dataFile);
        var firstService = new TaskTrackerService(firstRepository, new ActionLogger(_logFile));
        TaskItem created = firstService.CreateTask("Release website",
            new DateTime(2027, 1, 20), TaskPriority.Critical, "Aman");
        firstService.UpdateStatus(created.Id, TaskState.InProgress);

        // Recreate repository/service to simulate closing and reopening the application.
        var reopenedRepository = new JsonTaskRepository(_dataFile);
        var reopenedService = new TaskTrackerService(reopenedRepository, new ActionLogger(_logFile));

        TaskItem? loaded = reopenedService.FindById(created.Id);

        Assert.IsNotNull(loaded);
        Assert.AreEqual("Release website", loaded.Title);
        Assert.AreEqual(TaskState.InProgress, loaded.Status);
        Assert.AreEqual(TaskPriority.Critical, loaded.Priority);
    }

    [TestMethod]
    public void TaskCreationAndStatusUpdate_AreWrittenToLog()
    {
        var service = new TaskTrackerService(
            new JsonTaskRepository(_dataFile), new ActionLogger(_logFile));
        TaskItem task = service.CreateTask("Prepare demo", DateTime.Today.AddDays(2),
            TaskPriority.Medium, "Kisan");
        service.UpdateStatus(task.Id, TaskState.Done);

        string log = File.ReadAllText(_logFile);
        StringAssert.Contains(log, "Created task");
        StringAssert.Contains(log, "status changed");
    }

    [TestMethod]
    public void NewJsonRepository_CreatesFileWhenItDoesNotExist()
    {
        _ = new JsonTaskRepository(_dataFile);

        Assert.IsTrue(File.Exists(_dataFile));
        Assert.AreEqual(0, new JsonTaskRepository(_dataFile).GetAll().Count);
    }

    [TestMethod]
    public void ExportReport_WritesReportUsingPersistedTasks()
    {
        var service = new TaskTrackerService(
            new JsonTaskRepository(_dataFile), new ActionLogger(_logFile));
        service.CreateTask("Overdue API task", DateTime.Today.AddDays(-1),
            TaskPriority.High, "Aman");

        string reportPath = Path.Combine(_tempFolder, "report.txt");
        service.ExportTaskReport(reportPath, DateTime.Today);

        string savedReport = File.ReadAllText(reportPath);
        StringAssert.Contains(savedReport, "Overdue API task");
        StringAssert.Contains(savedReport, "OVERDUE TASKS");
    }
}
