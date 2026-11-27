namespace Contracts;

/// <summary>One inner page the teacher can edit.</summary>
public sealed class EditablePageLink
{
    public string Key { get; set; } = "";
    public string Title { get; set; } = "";
    /// <summary>Where the page is shown on the site.</summary>
    public string Url { get; set; } = "";
}

/// <summary>The edit form of one inner page, described by the API so the website can draw any page the same way.</summary>
public sealed class PageForm
{
    public EditablePageLink Page { get; set; } = new();
    public List<FormNode> Fields { get; set; } = [];
}

public static class FormKinds
{
    public const string Text = "text";
    public const string LongText = "long";
    public const string Number = "number";
    public const string Bool = "bool";
    public const string Link = "link";
    public const string Icon = "icon";
    public const string Color = "color";
    public const string Hidden = "hidden";
    public const string Group = "group";
    public const string List = "list";
    public const string Row = "row";
}

public sealed class FormNode
{
    /// <summary>The field's path, e.g. "Items[0].Title".</summary>
    public string Name { get; set; } = "";
    public string Label { get; set; } = "";
    /// <summary>See <see cref="FormKinds"/>.</summary>
    public string Kind { get; set; } = FormKinds.Text;
    public string Value { get; set; } = "";
    /// <summary>A list whose rows can be changed but not added, removed or reordered.</summary>
    public bool Fixed { get; set; }
    /// <summary>The fields of a group or row; the rows of a list (the last row of a list that isn't fixed is empty, for adding).</summary>
    public List<FormNode> Children { get; set; } = [];
}

public sealed class FormValue
{
    public string Name { get; set; } = "";
    public string Value { get; set; } = "";
}

/// <summary>What was typed, in the order it appears on the page.</summary>
public sealed class PageSubmission
{
    public List<FormValue> Values { get; set; } = [];
}

public sealed class PageSaveResult
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    /// <summary>When the save is refused: the form filled with what was typed.</summary>
    public PageForm? Form { get; set; }
}
