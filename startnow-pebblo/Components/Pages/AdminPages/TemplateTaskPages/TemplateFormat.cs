namespace startnow_pebblo.Components.Pages.AdminPages.TemplateTaskPages;

public static class TemplateFormat
{
    public static string Time(int? minutes)
    {
        if (minutes is null) return "-";
        int hours = minutes.Value / 60;
        int mins = minutes.Value % 60;
        if (hours == 0) return $"{mins}mins";
        if (mins == 0) return $"{hours}hr";
        return $"{hours}hr {mins}mins";
    }

    public static string Subtasks(int count)
    {
        return count == 1 ? "1 subtask" : $"{count} subtasks";
    }
}