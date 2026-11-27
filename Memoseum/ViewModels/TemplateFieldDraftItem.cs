using CommunityToolkit.Mvvm.ComponentModel;

namespace Memoseum.ViewModels;

public partial class TemplateFieldDraftItem : ObservableObject
{
    [ObservableProperty]
    private string prompt = string.Empty;

    [ObservableProperty]
    private int sortOrder;

    [ObservableProperty]
    private double pointsForCompletion = 10;

    [ObservableProperty]
    private double minWordCount = 0;

    public TemplateFieldDraftItem(int sortOrder)
    {
        this.sortOrder = sortOrder;
    }
}