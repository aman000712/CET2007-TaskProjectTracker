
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
        _tempFolder = Path.Combine(
            Path.GetTempPath(),
            "TaskTrackerIntegration",
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(_tempFolder);

        _dataFile = Path.Combine(_tempFolder, "tasks.json");
        _logFile = Path.Combine(_tempFolder, "activity.log");
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_tempFolder))
            Directory.Delete(_tempFolder, true);
    }

    [TestMethod]
    public void CreateAndUpdateTask_PersistsAfterRepositoryIsReopened()
    {
        var firstRepository = new JsonTaskRepository(_dataFile);

        var firstService = new TaskTrackerService(
            firstRepository,
            new ActionLogger(_logFile));

        TaskItem created = firstService.CreateTask(
            "Release website",
            new DateTime(2027, 1, 20),
            TaskPriority.Critical,
            "Aman");

        firstService.UpdateStatus(created.Id, TaskState.InProgress);

        // Recreate repository/service to simulate closing and reopening.
        var reopenedRepository = new JsonTaskRepository(_dataFile);

        var reopenedService = new TaskTrackerService(
            reopenedRepository,
            new ActionLogger(_logFile));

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
            new JsonTaskRepository(_dataFile),
            new ActionLogger(_logFile));

        TaskItem task = service.CreateTask(
            "Prepare demo",
            DateTime.Today.AddDays(2),
            TaskPriority.Medium,
            "Kisan");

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

        Assert.AreEqual(
            0,
            new JsonTaskRepository(_dataFile).GetAll().Count);
    }

    [TestMethod]
    public void ExportReport_WritesReportUsingPersistedTasks()
    {
        var service = new TaskTrackerService(
            new JsonTaskRepository(_dataFile),
            new ActionLogger(_logFile));

        service.CreateTask(
            "Overdue API task",
            DateTime.Today.AddDays(-1),
            TaskPriority.High,
            "Aman");

        string reportPath = Path.Combine(_tempFolder, "report.txt");

        service.ExportTaskReport(reportPath, DateTime.Today);

        string savedReport = File.ReadAllText(reportPath);

        StringAssert.Contains(savedReport, "Overdue API task");
        StringAssert.Contains(savedReport, "OVERDUE TASKS");
    }

    // NEW TEST 1: Polymorphic JSON persistence
    [TestMethod]
    public void PolymorphicTasks_PersistConcreteTypesAfterReopened()
    {
        var firstRepository = new JsonTaskRepository(_dataFile);

        var firstService = new TaskTrackerService(
            firstRepository,
            new ActionLogger(_logFile));

        TaskItem bug = firstService.CreateBugTask(
            "Fix payment error",
            new DateTime(2027, 1, 15),
            TaskPriority.High,
            "Aman",
            severity: "High");

        TaskItem feature = firstService.CreateFeatureTask(
            "Add dashboard",
            new DateTime(2027, 1, 20),
            TaskPriority.Medium,
            "Kisan",
            estimatedHours: 12);

        // Reopen repository to verify actual JSON persistence.
        var reopenedRepository = new JsonTaskRepository(_dataFile);

        var reopenedService = new TaskTrackerService(
            reopenedRepository,
            new ActionLogger(_logFile));

        TaskItem? loadedBug = reopenedService.FindById(bug.Id);
        TaskItem? loadedFeature = reopenedService.FindById(feature.Id);

        Assert.IsNotNull(loadedBug);
        Assert.IsInstanceOfType(loadedBug, typeof(BugTask));

        Assert.AreEqual(
            "High",
            ((BugTask)loadedBug).Severity);

        Assert.IsNotNull(loadedFeature);
        Assert.IsInstanceOfType(loadedFeature, typeof(FeatureTask));

        Assert.AreEqual(
            12,
            ((FeatureTask)loadedFeature).EstimatedHours);
    }

    // NEW TEST 2: Empty or whitespace-only JSON file
    [TestMethod]
    public void JsonRepository_EmptyOrWhitespaceFile_LoadsEmptyList()
    {
        File.WriteAllText(_dataFile, "   ");

        var repository = new JsonTaskRepository(_dataFile);

        Assert.AreEqual(0, repository.GetAll().Count);
    }

    // NEW TEST 3: Corrupted JSON file
    [TestMethod]
    public void JsonRepository_CorruptedFile_ThrowsInvalidDataException()
    {
        File.WriteAllText(_dataFile, "{broken json");

        Assert.ThrowsException<InvalidDataException>(() =>
            new JsonTaskRepository(_dataFile));
    }
}
