using System;
using System.Collections.Generic;

namespace proekt.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public DateOnly BirthDate { get; set; }

    public DateOnly HireDate { get; set; }

    public DateOnly? FireDate { get; set; }

    public int? DepartmentId { get; set; }

    public int? PositionId { get; set; }

    public virtual Department? Department { get; set; }

    public virtual Position? Position { get; set; }
}
