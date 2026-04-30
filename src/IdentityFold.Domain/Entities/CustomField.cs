namespace IdentityFold.Domain.Entities;

public class CustomField
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string FieldType { get; private set; } = string.Empty; // text, number, date, enum
    public string? Options { get; private set; } // JSON array for enum options
    public string Group { get; private set; } = string.Empty; // basic, work, security
    public bool IsRequired { get; private set; }
    public bool IsVisible { get; private set; } = true;
    public int SortOrder { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private CustomField() { }

    public static CustomField Create(
        string name,
        string code,
        string fieldType,
        string? options,
        string group,
        bool isRequired,
        int sortOrder)
    {
        return new CustomField
        {
            Id = Guid.NewGuid(),
            Name = name,
            Code = code,
            FieldType = fieldType,
            Options = options,
            Group = group,
            IsRequired = isRequired,
            IsVisible = true,
            SortOrder = sortOrder,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string name,
        string fieldType,
        string? options,
        string group,
        bool isRequired,
        bool isVisible,
        int sortOrder)
    {
        Name = name;
        FieldType = fieldType;
        Options = options;
        Group = group;
        IsRequired = isRequired;
        IsVisible = isVisible;
        SortOrder = sortOrder;
        UpdatedAt = DateTime.UtcNow;
    }
}
