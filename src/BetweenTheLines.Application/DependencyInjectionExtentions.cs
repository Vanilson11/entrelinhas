using BetweenTheLines.Application.UseCases.DoLogin;
using BetweenTheLines.Application.UseCases.ReadingSheets.Delete;
using BetweenTheLines.Application.UseCases.ReadingSheets.GetAll;
using BetweenTheLines.Application.UseCases.ReadingSheets.GetBooksReadByMont;
using BetweenTheLines.Application.UseCases.ReadingSheets.GetById;
using BetweenTheLines.Application.UseCases.ReadingSheets.Register;
using BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterReadBookByMonth;
using BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterReadBooksByGenderAndMonth;
using BetweenTheLines.Application.UseCases.ReadingSheets.Report.Excel.FilterUnreadBookByMonth;
using BetweenTheLines.Application.UseCases.ReadingSheets.Report.Pdf;
using BetweenTheLines.Application.UseCases.ReadingSheets.Update;
using BetweenTheLines.Application.UseCases.Users.ChangePassword;
using BetweenTheLines.Application.UseCases.Users.DeleteProfile;
using BetweenTheLines.Application.UseCases.Users.GetProfile;
using BetweenTheLines.Application.UseCases.Users.Register;
using BetweenTheLines.Application.UseCases.Users.UpdateProfile;
using Microsoft.Extensions.DependencyInjection;

namespace BetweenTheLines.Application;
public static class DependencyInjectionExtentions
{
    public static void AddApplication(this IServiceCollection services)
    {
        AddUseCases(services);
    }

    private static void AddUseCases(IServiceCollection services)
    {
        services.AddScoped<IGetAllReadingSheetsUseCase, GetAllReadingSheetsUseCase>();
        services.AddScoped<IRegisterReadingSheetUseCase, RegisterReadingSheetUseCase>();
        services.AddScoped<IGetReadingSheetByIdUseCase, GetReadingSheetByIdUseCase>();
        services.AddScoped<IDeleteReadingSheetUseCase, DeleteReadingSheetUseCase>();
        services.AddScoped<IUpdateReadingSheetUseCase, UpdateReadingSheetUseCase>();
        services.AddScoped<IReportFilterBooksReadByMonthExcelUseCase, ReportFilterBooksReadByMonthExcelUseCase>();
        services.AddScoped<IReportUnreadBooksByMonthUseCase, ReportUnreadBooksByMonthUseCase>();
        services.AddScoped<IReportFilterReadBooksByGenderAndMonthUseCase, ReportFilterReadBooksByGenderAndMonthUseCase>();
        services.AddScoped<IGetBooksReadByMontUseCase, GetBooksReadByMontUseCase>();
        services.AddScoped<IReportReadingSheetBookUseCase, ReportReadingSheetBookUseCase>();
        services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
        services.AddScoped<IDoLoginUseCase, DoLoginUseCase>();
        services.AddScoped<IGetProfileUserUseCase, GetProfileUserUseCase>();
        services.AddScoped<IUpdateProfileUseCase, UpdateProfileUseCase>();
        services.AddScoped<IChangePasswordUseCase, ChangePasswordUseCase>();
        services.AddScoped<IDeleteProfileUseCase, DeleteProfileUseCase>();
    }
}
