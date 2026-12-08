using System.ComponentModel.DataAnnotations;
using ALB.Resources;

namespace ALB.CommonLibrary.Attributes;

/// <summary>Specifies that a data field value is required.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public class NotEmptyAttribute : ValidationAttribute
{
    /// <summary>Initializes a new instance of the
    /// <see cref="T:System.ComponentModel.DataAnnotations.RequiredAttribute" /> class.
    /// </summary>
    public NotEmptyAttribute() : base(ErrorMessagesResources.Required) { }

    /// <summary>Gets or sets a value that indicates whether an empty string is allowed.</summary>
    /// <returns>
    /// <see langword="true" /> if an empty string is allowed; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
    public bool AllowEmptyStrings { get; set; }

    /// <summary>Checks that the value of the required data field is not empty.</summary>
    /// <param name="value">The data field value to validate.</param>
    /// <exception cref="T:System.ComponentModel.DataAnnotations.ValidationException">The data field value was <see langword="null" />.</exception>
    /// <returns>
    /// <see langword="true" /> if validation is successful; otherwise, <see langword="false" />.</returns>
    public override bool IsValid(object? value)
    {
        if (value == null)
            return false;
        return this.AllowEmptyStrings || !(value is string str) || !string.IsNullOrWhiteSpace(str);
    }
}
