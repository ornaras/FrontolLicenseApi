namespace FrontolLicenseApi;

public static class Constants
{
    public static class Locales {

        public const string LicenseInfoHeader = "Информация по лицензиям:";
        public const string LicenseInfoItem = "<br/>" +
            "====================================<br/>" +
            "Лицензия: <b>{Code}</b><br/>" +
            "Статус: {Status}<br/>" +
            "Срок окончании лицензии: <b>{ExpiredAt}</b>";
        public const string LicenseStatusNotFound = "<b>отсутствует</b>";
        public const string LicenseStatusExpired = "<b>истек</b>";
        public const string LicenseStatusHealthy = "<b>в работе</b>";

        public const string MissingLicenseInQueryPlanfixRequest = "В описании отсутствуют коды лицензий Frontol.";
        //public const string MissingLicenseInQueryPlanfixRequest = "В описании отсутствуют коды лицензий Frontol."
        //public const string MissingLicenseInQueryPlanfixRequest = "В описании отсутствуют коды лицензий Frontol."
    }
}
