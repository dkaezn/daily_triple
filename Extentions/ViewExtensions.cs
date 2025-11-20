// Extensions/ViewExtensions.cs
using Microsoft.Maui.Controls;

namespace HabitTrackerApp.Extensions
{
    public static class ViewExtensions
    {
        public static T FindParentOfType<T>(this Element element) where T : Element
        {
            while (element != null)
            {
                if (element is T typedElement)
                    return typedElement;
                element = element.Parent;
            }
            return null;
        }
    }
}