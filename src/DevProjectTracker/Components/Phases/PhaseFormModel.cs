using System.ComponentModel.DataAnnotations;
using DevProjectTracker.Domain;
using DevProjectTracker.Services.Models;

namespace DevProjectTracker.Components.Phases;

public sealed class PhaseFormModel
{
    [Required(ErrorMessage = "Phase name is required.")]
    public string Name { get; set; } = string.Empty;

    public PhaseInput ToInput()
    {
        return new PhaseInput(Name);
    }

    public static PhaseFormModel ForEdit(Phase phase)
    {
        return new PhaseFormModel { Name = phase.Name };
    }
}
