namespace ActivityManager.Models;

public class Category
{
    public int CategoryNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Active { get; set; }
}

public class Progress
{
    public int ProgressNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Active { get; set; }
}

public class ItemType
{
    public int ItemTypeNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Active { get; set; }
}

public class Priority
{
    public int PriorityNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Active { get; set; }
}

public class ImoArea
{
    public int ImoAreaNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Active { get; set; }
}

public class Employee
{
    public int EmployeeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ManagerId { get; set; }
}

public class AssignedTo
{
    public int AssignedToNumber { get; set; }
    public int EmployeeId { get; set; }
    public int ActivityId { get; set; }
}

public class KeyStakeholder
{
    public int KeyStakeholderId { get; set; }
    public int EmployeeId { get; set; }
    public int ActivityId { get; set; }
}
