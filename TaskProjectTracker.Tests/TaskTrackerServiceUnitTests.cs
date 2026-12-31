
using TaskProjectTracker;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TaskProjectTracker.Tests;

[TestClass]
public class TaskTrackerServiceUnitTests
{
    private string _tempFolder = null!;
    private TaskTrackerService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _tempFolder = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(_tempFolder);

        _service = new TaskTrackerService(
            new InMemoryTaskRepository(),
            new ActionLogger(Path.Combine(_tempFolder, "unit.log")));
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_tempFolder))
            Directory.Delete(_tempFolder, true);
    }

    [TestMethod]
    public void CreateTask_ValidDetails_CreatesTaskWithUniqueIdAndTodoStatus()
    {
        TaskItem task = _service.CreateTask(
            "Prepare report",
            new DateTime(2027, 1, 10),
            TaskPriority.High,
            "Aman");

        Assert.AreEqual(1, task.Id);
        Assert.AreEqual("Prepare report", task.Title);
        Assert.AreEqual(TaskState.ToDo, task.Status);
    }

    [TestMethod]
    public void CreateTask_SecondTask_GeneratesDifferentId()
    {
        TaskItem first = _service.CreateTask(
            "Task one", DateTime.Today.AddDays(1),
            TaskPriority.Low, "Aman");

        TaskItem second = _service.CreateTask(
            "Task two", DateTime.Today.AddDays(2),
            TaskPriority.Medium, "Hari");

        Assert.AreNotEqual(first.Id, second.Id);
        Assert.AreEqual(2, second.Id);
    }

    [TestMethod]
    public void CreateTask_EmptyTitle_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            _service.CreateTask(
                " ", DateTime.Today, TaskPriority.Low, "Aman"));
    }

    [TestMethod]
    public void CreateTask_EmptyAssignee_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            _service.CreateTask(
                "Write tests", DateTime.Today, TaskPriority.Low, " "));
    }

    [TestMethod]
    public void UpdateStatus_ExistingTask_ChangesStatus()
    {
        TaskItem task = _service.CreateTask(
            "Write tests", DateTime.Today,
            TaskPriority.High, "Aman");

        _service.UpdateStatus(task.Id, TaskState.InProgress);

        Assert.AreEqual(
            TaskState.InProgress,
            _service.FindById(task.Id)!.Status);
    }

    [TestMethod]
    public void UpdateStatus_UnknownId_ThrowsKeyNotFoundException()
    {
        Assert.ThrowsException<KeyNotFoundException>(() =>
            _service.UpdateStatus(999, TaskState.Done));
    }

    [TestMethod]
    public void SearchTasks_FindsTitleDescriptionAndAssignee()
    {
        _service.CreateTask(
            "Build login", DateTime.Today, TaskPriority.High,
            "Aman", "Create authentication page");

        _service.CreateTask(
            "Prepare report", DateTime.Today, TaskPriority.Low,
            "Hari", "Weekly progress");

        Assert.AreEqual(1, _service.SearchTasks("LOGIN").Count);
        Assert.AreEqual(1, _service.SearchTasks("authentication").Count);
        Assert.AreEqual(1, _service.SearchTasks("Hari").Count);
    }

    [TestMethod]
    public void SortByPriority_ReturnsCriticalBeforeLow()
    {
        _service.CreateTask(
            "Low task", DateTime.Today.AddDays(1),
            TaskPriority.Low, "A");

        _service.CreateTask(
            "Critical task", DateTime.Today.AddDays(2),
            TaskPriority.Critical, "B");

        _service.CreateTask(
            "High task", DateTime.Today,
            TaskPriority.High, "C");

        IReadOnlyList<TaskItem> result = _service.SortByPriority();

        Assert.AreEqual(TaskPriority.Critical, result[0].Priority);
        Assert.AreEqual(TaskPriority.High, result[1].Priority);
        Assert.AreEqual(TaskPriority.Low, result[2].Priority);
    }

    [TestMethod]
    public void SortByDeadline_ReturnsEarliestDueDateFirst()
    {
        _service.CreateTask(
            "Later", new DateTime(2027, 2, 10),
            TaskPriority.High, "A");

        _service.CreateTask(
            "Sooner", new DateTime(2027, 1, 5),
            TaskPriority.Low, "B");

        Assert.AreEqual("Sooner", _service.SortByDeadline()[0].Title);
    }

    [TestMethod]
    public void ExportTaskReport_SeparatesOverdueAndUpcomingAndExcludesDone()
    {
        DateTime today = new(2027, 1, 10);

        TaskItem overdue = _service.CreateTask(
            "Late task", today.AddDays(-2),
            TaskPriority.High, "Aman");

        TaskItem upcoming = _service.CreateTask(
            "Upcoming task", today.AddDays(3),
            TaskPriority.Medium, "Hari");

        TaskItem completed = _service.CreateTask(
            "Completed task", today.AddDays(-1),
            TaskPriority.Low, "Aman");

        _service.UpdateStatus(completed.Id, TaskState.Done);

        string reportPath = Path.Combine(_tempFolder, "report.txt");

        string report = _service.ExportTaskReport(reportPath, today, 7);

        StringAssert.Contains(report, "Late task");
        StringAssert.Contains(report, "Upcoming task");
        Assert.IsFalse(report.Contains("Completed task"));
        Assert.IsTrue(File.Exists(reportPath));
    }

    // NEW TEST 1: Bug task creation and summary
    [TestMethod]
    public void CreateBugTask_ValidDetails_SetsSeverityAndFormatsSummary()
    {
        TaskItem task = _service.CreateBugTask(
            "Fix login bug",
            new DateTime(2027, 1, 15),
            TaskPriority.High,
            "Aman",
            severity: "Critical");

        Assert.IsInstanceOfType(task, typeof(BugTask));

        string summary = task.GetSummary();

        StringAssert.Contains(summary, "[Bug]");
        StringAssert.Contains(summary, "Severity: Critical");
    }

    // NEW TEST 2: Feature task creation and summary
    [TestMethod]
    public void CreateFeatureTask_ValidDetails_SetsHoursAndFormatsSummary()
    {
        TaskItem task = _service.CreateFeatureTask(
            "Add dashboard",
            new DateTime(2027, 1, 20),
            TaskPriority.Medium,
            "Hari",
            estimatedHours: 6);

        Assert.IsInstanceOfType(task, typeof(FeatureTask));

        string summary = task.GetSummary();

        StringAssert.Contains(summary, "[Feature]");
        StringAssert.Contains(summary, "Est: 6h");
    }

    // NEW TEST 3: Binary Search
    [TestMethod]
    public void BinarySearchById_ExistingAndUnknownId_ReturnsExpectedResult()
    {
        _service.CreateTask(
            "Task one", new DateTime(2027, 1, 10),
            TaskPriority.Low, "Aman");

        _service.CreateTask(
            "Task two", new DateTime(2027, 1, 11),
            TaskPriority.High, "Hari");

        _service.CreateTask(
            "Task three", new DateTime(2027, 1, 12),
            TaskPriority.Medium, "Aman");

        TaskItem? found = _service.BinarySearchById(2);

        Assert.IsNotNull(found);
        Assert.AreEqual(2, found.Id);
        Assert.AreEqual("Task two", found.Title);

        TaskItem? missing = _service.BinarySearchById(999);

        Assert.IsNull(missing);
    }

    // NEW TEST 4: Bubble Sort by Priority
    [TestMethod]
    public void SortByPriorityBubbleSort_MatchesLinqOrder()
    {
        _service.CreateTask(
            "Medium later", new DateTime(2027, 1, 5),
            TaskPriority.Medium, "Aman");

        _service.CreateTask(
            "Critical task", new DateTime(2027, 1, 10),
            TaskPriority.Critical, "Hari");

        _service.CreateTask(
            "Medium earlier", new DateTime(2027, 1, 2),
            TaskPriority.Medium, "Aman");

        _service.CreateTask(
            "Low task", new DateTime(2027, 1, 1),
            TaskPriority.Low, "Hari");

        List<int> linqOrder = _service.SortByPriority()
            .Select(t => t.Id)
            .ToList();

        List<int> bubbleSortOrder = _service.SortByPriorityBubbleSort()
            .Select(t => t.Id)
            .ToList();

        CollectionAssert.AreEqual(linqOrder, bubbleSortOrder);
    }

    // NEW TEST 5: Bubble Sort by Deadline
    [TestMethod]
    public void SortByDeadlineBubbleSort_MatchesLinqOrder()
    {
        _service.CreateTask(
            "Low priority same date", new DateTime(2027, 1, 5),
            TaskPriority.Low, "Aman");

        _service.CreateTask(
            "High priority earlier", new DateTime(2027, 1, 2),
            TaskPriority.High, "Hari");

        _service.CreateTask(
            "Critical priority same date", new DateTime(2027, 1, 5),
            TaskPriority.Critical, "Aman");

        _service.CreateTask(
            "Medium priority earliest", new DateTime(2027, 1, 1),
            TaskPriority.Medium, "Hari");

        List<int> linqOrder = _service.SortByDeadline()
            .Select(t => t.Id)
            .ToList();

        List<int> bubbleSortOrder = _service.SortByDeadlineBubbleSort()
            .Select(t => t.Id)
            .ToList();

        CollectionAssert.AreEqual(linqOrder, bubbleSortOrder);
    }
}
