using System.Globalization;

namespace RequestApproval.Application.Common.Extensions;

public class DateTimeExtensions
{
    public static int ToShamsiInt(DateTime date)
    {
        var pc = new PersianCalendar();
        var year = pc.GetYear(date);
        var month = pc.GetMonth(date);
        var day = pc.GetDayOfMonth(date);

        return year * 10000 + month * 100 + day;
    }
}