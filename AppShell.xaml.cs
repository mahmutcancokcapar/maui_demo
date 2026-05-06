namespace maui_demo;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        var loginContent = new ShellContent
        {
            Route = "login",
            Content = services.GetRequiredService<Pages.LoginPage>()
        };
        Shell.SetNavBarIsVisible(loginContent, false);
        Items.Add(loginContent);

        var dashboardPage = services.GetRequiredService<Pages.DashboardPage>();
        var applicationsPage = services.GetRequiredService<Pages.ApplicationsPage>();
        var profilePage = services.GetRequiredService<Pages.ProfilePage>();

        var tabBar = new TabBar
        {
            Items =
            {
                new Tab
                {
                    Title = "Dashboard",
                    Icon = ImageSource.FromFile("home.svg"),
                    Items = { new ShellContent { Route = "dashboard", Content = dashboardPage } }
                },
                new Tab
                {
                    Title = "Applications",
                    Icon = ImageSource.FromFile("apps.svg"),
                    Items = { new ShellContent { Route = "applications", Content = applicationsPage } }
                },
                new Tab
                {
                    Title = "Profile",
                    Icon = ImageSource.FromFile("person.svg"),
                    Items = { new ShellContent { Route = "profile", Content = profilePage } }
                }
            }
        };

        Items.Add(tabBar);

        Routing.RegisterRoute("applicationdetail", typeof(Pages.ApplicationDetailPage));
        Routing.RegisterRoute("newapplication", typeof(Pages.NewApplicationPage));
    }
}

