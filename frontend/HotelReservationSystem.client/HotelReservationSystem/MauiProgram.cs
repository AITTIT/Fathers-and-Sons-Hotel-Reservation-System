using HotelReservationSystem.Features.Admin;
using HotelReservationSystem.Features.Auth;
using HotelReservationSystem.Features.Common;
using HotelReservationSystem.Features.RoomSearch;
using HotelReservationSystem.Features.Rooms;
using HotelReservationSystem.Features.Staff;
using Microsoft.Extensions.Logging;

namespace HotelReservationSystem
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Backend API. One client, so all services share the signed-in session.
            builder.Services.AddSingleton(new ApiClient(new HttpClient
            {
                BaseAddress = ApiSettings.BaseAddress,
                Timeout = TimeSpan.FromSeconds(15),
            }));
            builder.Services.AddSingleton<IRoomService, ApiRoomService>();

            // Auth
            builder.Services.AddSingleton<IAuthService, ApiAuthService>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPage>();

            // Room search feature
            builder.Services.AddTransient<RoomSearchViewModel>();
            builder.Services.AddTransient<RoomSearchPage>();
            builder.Services.AddTransient<RoomResultsViewModel>();
            builder.Services.AddTransient<RoomResultsPage>();

            // Staff dashboard
            builder.Services.AddTransient<StaffDashboardViewModel>();
            builder.Services.AddTransient<StaffDashboardPage>();

            // Admin user management
            builder.Services.AddSingleton<IUserAdminService, ApiUserAdminService>();
            builder.Services.AddTransient<AdminUsersViewModel>();
            builder.Services.AddTransient<AdminUsersPage>();

            // Admin hotel and room management
            builder.Services.AddSingleton<IHotelAdminService, ApiHotelAdminService>();
            builder.Services.AddTransient<AdminHotelsViewModel>();
            builder.Services.AddTransient<AdminHotelsPage>();

#if WINDOWS
            // Remove the native WinUI input chrome so our rounded Border fields are the only outline.
            Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoChrome", (handler, _) =>
                handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0));
            Microsoft.Maui.Handlers.DatePickerHandler.Mapper.AppendToMapping("NoChrome", (handler, _) =>
                handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0));
            Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("NoChrome", (handler, _) =>
                handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0));
#endif

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
