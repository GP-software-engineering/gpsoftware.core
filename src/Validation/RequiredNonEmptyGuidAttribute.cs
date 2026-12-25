using System;
using System.ComponentModel.DataAnnotations;

namespace GPSoftware.Core.Validation {

    /// <summary>
    ///     Validates that a <see cref="Guid"/> property is not <see cref="Guid.Empty"/>.
    /// </summary>
    /// <remarks>
    ///     The standard <see cref="RequiredAttribute"/> succeeds even when the value is <see cref="Guid.Empty"/>
    ///     (00000000-0000-0000-0000-000000000000); this attribute rejects that value.
    /// </remarks>
    /// <example>
    ///     Usage in a DTO or Command class:
    ///     <code>
    ///     public class CreateUserCommand
    ///     {
    ///         [RequiredNonEmptyGuid(ErrorMessage = "The TenantId cannot be empty.")]
    ///         public Guid TenantId { get; set; }
    ///     }
    ///     </code>
    /// </example>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class RequiredNonEmptyGuidAttribute : ValidationAttribute {

        public RequiredNonEmptyGuidAttribute() {
            ErrorMessage = "The {0} field is required.";
        }

        /// <inheritdoc />
        public override bool IsValid(object? value) {
            return value is Guid guid && guid != Guid.Empty;
        }
    }
}
