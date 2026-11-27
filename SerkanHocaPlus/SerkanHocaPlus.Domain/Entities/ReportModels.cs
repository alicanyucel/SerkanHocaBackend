namespace Contracts;

// ---- The teacher's yearly report: income from approved orders and the lessons that took place ----

public sealed class YearReport
{
    public int Year { get; set; }
    /// <summary>Years with orders or lessons, and the current one; newest first.</summary>
    public List<int> Years { get; set; } = [];
    /// <summary>Always twelve, January first.</summary>
    public List<MonthReport> Months { get; set; } = [];
    public List<ProgramReport> Programs { get; set; } = [];
    /// <summary>The paid orders of the year (also ones refunded later), oldest first.</summary>
    public List<ReportOrder> Orders { get; set; } = [];
    /// <summary>The money given back in the year, oldest first.</summary>
    public List<ReportRefund> Refunds { get; set; } = [];
    /// <summary>The lessons that took place and counted, oldest first.</summary>
    public List<ReportLesson> Lessons { get; set; } = [];

    /// <summary>The whole year as one row.</summary>
    public MonthReport Total() => new()
    {
        Orders = Months.Sum(m => m.Orders), Income = Months.Sum(m => m.Income), Discount = Months.Sum(m => m.Discount),
        Card = Months.Sum(m => m.Card), Transfer = Months.Sum(m => m.Transfer), Cash = Months.Sum(m => m.Cash), Refunded = Months.Sum(m => m.Refunded), LessonHours = Months.Sum(m => m.LessonHours),
        StudentLessons = Months.Sum(m => m.StudentLessons), Makeups = Months.Sum(m => m.Makeups), NewMembers = Months.Sum(m => m.NewMembers),
    };
}

public sealed class MonthReport
{
    public int Month { get; set; }
    public int Orders { get; set; }
    /// <summary>What was paid (VAT included).</summary>
    public decimal Income { get; set; }
    public decimal Discount { get; set; }
    /// <summary>Income paid by card, by bank transfer, and in cash.</summary>
    public decimal Card { get; set; }
    public decimal Transfer { get; set; }
    public decimal Cash { get; set; }
    /// <summary>Money given back in this month, whenever the order was paid.</summary>
    public decimal Refunded { get; set; }
    public decimal Net => Income - Refunded;
    /// <summary>Times the teacher taught: a group lesson counts once.</summary>
    public int LessonHours { get; set; }
    /// <summary>Lessons per student: a group lesson counts for each.</summary>
    public int StudentLessons { get; set; }
    /// <summary>Student lessons that were make-ups.</summary>
    public int Makeups { get; set; }
    public int NewMembers { get; set; }
}

public sealed class ProgramReport
{
    public string Program { get; set; } = "";
    public string Title { get; set; } = "";
    /// <summary>Packages of this programme in approved orders.</summary>
    public int Sold { get; set; }
    public int StudentLessons { get; set; }
}

public sealed class ReportOrder
{
    public int Id { get; set; }
    /// <summary>When it was approved (the order date for orders approved before that was recorded).</summary>
    public DateTime Paid { get; set; }
    public DateTime Ordered { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Products { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public string Coupon { get; set; } = "";
    public string Method { get; set; } = "";
    public string Note { get; set; } = "";
    public string Status { get; set; } = "";
    /// <summary>All that has been given back for this order.</summary>
    public decimal Refunded { get; set; }
}

public sealed class ReportRefund
{
    public DateTime Date { get; set; }
    public int OrderId { get; set; }
    public string Name { get; set; } = "";
    public decimal Amount { get; set; }
    public string Note { get; set; } = "";
}

public sealed class ReportLesson
{
    public DateTime Start { get; set; }
    public string Student { get; set; } = "";
    public string Program { get; set; } = "";
    public bool Makeup { get; set; }
}
