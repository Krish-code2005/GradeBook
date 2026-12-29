using MudBlazor;

namespace GradeBook.Shared.Theme;

public static class AppTheme
{
    public static readonly MudTheme Theme = new()
    {
        PaletteLight = new PaletteLight
        {
            Background = AppColors.Background,
            Surface = AppColors.Surface,
            TextPrimary = AppColors.Text,
            TextSecondary = AppColors.TextMuted,
            Primary = AppColors.Primary,
            PrimaryContrastText = AppColors.OnPrimary,
            Success = AppColors.Pass,
            Error = AppColors.Fail,
            Divider = AppColors.Divider,
            LinesDefault = AppColors.Divider,
            TableLines = AppColors.Divider,
            DrawerBackground = AppColors.Primary,
            DrawerText = AppColors.OnPrimary,
            DrawerIcon = AppColors.OnPrimary
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = AppSizes.Radius,
            DrawerWidthLeft = AppSizes.SidebarWidth
        },
        Typography = new Typography
        {
            Default = new DefaultTypography { FontFamily = ["Public Sans", "sans-serif"], FontSize = "14px" },
            H4 = new H4Typography { FontSize = "22px", FontWeight = "600", LineHeight = "28px" },
            H6 = new H6Typography { FontSize = "16px", FontWeight = "600", LineHeight = "22px" },
            Body1 = new Body1Typography { FontSize = "14px", LineHeight = "20px" },
            Body2 = new Body2Typography { FontSize = "13px", LineHeight = "18px" },
            Button = new ButtonTypography { FontSize = "14px", FontWeight = "500", TextTransform = "none" }
        }
    };
}