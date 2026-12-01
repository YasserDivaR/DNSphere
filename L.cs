namespace DNSphere;

public static class L
{
    private static readonly Dictionary<string, string[]> Map = new()
    {
        ["about"] = new[] { "درباره", "About" },
        ["adapters"] = new[] { "کارت‌های شبکه", "Network adapters" },
        ["dnsList"] = new[] { "DNSهای عمومی", "Public DNS" },
        ["updateList"] = new[] { "بروزرسانی لیست DNS", "Update DNS list" },
        ["testAll"] = new[] { "تست همه و مرتب‌سازی", "Test all & sort" },
        ["manage"] = new[] { "مدیریت لیست", "Manage list" },
        ["best"] = new[] { "بهترین DNS", "Best DNS" },
        ["restore"] = new[] { "بازگشت قبلی", "Restore" },
        ["hintDns1"] = new[] { "Preferred DNS", "Preferred DNS" },
        ["hintDns2"] = new[] { "Alternate DNS", "Alternate DNS" },
        ["default"] = new[] { "مقادیر پیش‌فرض", "Defaults" },
        ["refresh"] = new[] { "بروزرسانی", "Refresh" },
        ["reset"] = new[] { "DNS خودکار (DHCP)", "Auto DNS (DHCP)" },
        ["apply"] = new[] { "اعمال DNS", "Apply DNS" },
        ["search"] = new[] { "جستجو...", "Search..." },
        ["langBtn"] = new[] { "EN", "فا" },
        ["tipDnsList"] = new[] { "برای انتخاب و تست، روی هر کارت کلیک کنید", "Click a card to select it and test its speed" },
        ["tipLang"] = new[] { "تغییر زبان", "Change language" },
        ["adapterOn"] = new[] { "فعال و متصل", "Active & connected" },
        ["adapterNoGw"] = new[] { "فعال (بدون گیتوی)", "Active (no gateway)" },
        ["adapterOff"] = new[] { "غیرفعال", "Disabled" },
        ["noAdapters"] = new[] { "هیچ کارت شبکه فیزیکی پیدا نشد.", "No physical network adapter was found." },
        ["adaptersFound"] = new[] { "{0} کارت شبکه فیزیکی پیدا شد.", "{0} physical network adapter(s) found." },
        ["adaptersError"] = new[] { "خطا در خواندن کارت‌های شبکه: ", "Failed to read network adapters: " },
        ["dnsSelected"] = new[] { "DNS «{0}» انتخاب شد. برای اعمال، «اعمال DNS» را بزنید.", "DNS \"{0}\" selected. Press \"Apply DNS\" to use it." },
        ["testing"] = new[] { "در حال تست پاسخ‌دهی DNSها...", "Testing DNS response times..." },
        ["testDone"] = new[] { "تست تمام شد: {0} از {1} DNS پاسخ دادند؛ لیست بر اساس سرعت پاسخ مرتب شد.", "Test finished: {0} of {1} DNS servers responded; list sorted by response time." },
        ["noneResponded"] = new[] { "هیچ DNS ای به تست پاسخ نداد.", "No DNS server responded to the test." },
        ["bestApplied"] = new[] { "بهترین DNS ({0} با {1}ms) روی «{2}» اعمال شد.", "Best DNS ({0}, {1} ms) applied to \"{2}\"." },
        ["downloading"] = new[] { "در حال دریافت لیست DNS از اینترنت...", "Downloading the DNS list..." },
        ["listUpdated"] = new[] { "لیست DNS بروزرسانی شد ({0} مورد) و در DNS_List.txt کنار برنامه ذخیره شد.", "DNS list updated ({0} items) and saved to DNS_List.txt next to the app." },
        ["listFailed"] = new[] { "بروزرسانی لیست DNS ناموفق بود؛ لیست قبلی حفظ شد. (", "DNS list update failed; the previous list was kept. (" },
        ["pickAdapter"] = new[] { "لطفا یک کارت شبکه را انتخاب کنید.", "Please select a network adapter." },
        ["dns1Invalid"] = new[] { "DNS اول معتبر نیست.", "The primary DNS is not valid." },
        ["dns2Invalid"] = new[] { "DNS دوم معتبر نیست.", "The secondary DNS is not valid." },
        ["adapterDisabledNote"] = new[] { " (توجه: این کارت شبکه غیرفعال است.)", " (Note: this adapter is disabled.)" },
        ["resetDone"] = new[] { "DNS روی حالت خودکار (DHCP) برگشت.", "DNS was set back to automatic (DHCP)." },
        ["flushing"] = new[] { "در حال پاک‌سازی کش DNS...", "Flushing the DNS cache..." },
        ["customSaved"] = new[] { "لیست DNS شخصی ذخیره شد و لیست بروزرسانی شد.", "Your custom DNS list was saved and the list refreshed." },
        ["noBackup"] = new[] { "برای این کارت شبکه DNS قبلی ذخیره نشده است.", "No previous DNS is stored for this adapter." },
        ["restored"] = new[] { "DNS قبلی بازگردانده شد.", "Previous DNS restored." },
        ["searchCount"] = new[] { "{0} مورد پیدا شد.", "{0} item(s) found." },
        ["emptyFile"] = new[] { "فایل دانلودشده خالی یا نامعتبر است.", "The downloaded file is empty or invalid." },
        ["netOk"] = new[] { "DNS با موفقیت تنظیم شد.", "DNS was set successfully." },
        ["netErr"] = new[] { "خطا در تنظیم DNS: ", "Failed to set DNS: " },
        ["ipconfigFail"] = new[] { "اجرای ipconfig ممکن نشد.", "Could not run ipconfig." },
        ["flushTimeout"] = new[] { "پاک‌سازی کش DNS بیش از حد طول کشید.", "Flushing the DNS cache took too long." },
        ["flushOk"] = new[] { "کش DNS با موفقیت پاک‌سازی شد (Flush DNS).", "DNS cache flushed successfully." },
        ["flushFail"] = new[] { "پاک‌سازی کش DNS ناموفق بود (کد {0}).", "Flushing the DNS cache failed (code {0})." },
        ["flushError"] = new[] { "خطا در پاک‌سازی کش DNS: ", "Failed to flush the DNS cache: " },
        ["mgrTitleBar"] = new[] { "مدیریت لیست DNS", "DNS list manager" },
        ["mgrTitle"] = new[] { "لیست DNS شخصی شما", "Your custom DNS list" },
        ["mgrInfo"] = new[] { "کارت‌هایی با آیکون شخص، شخصی‌اند. DNSهای آنلاین را برای ویرایش، با «افزودن» کپی کنید.", "Cards with a person icon are yours. Copy an online DNS with \"Add\" to edit it." },
        ["hintName"] = new[] { "نام (Name)", "Name" },
        ["hintNote"] = new[] { "توضیح (اختیاری)", "Note (optional)" },
        ["hintPrimary"] = new[] { "DNS اول (Primary)", "Primary DNS" },
        ["hintSecondary"] = new[] { "DNS دوم (Secondary، اختیاری)", "Secondary DNS (optional)" },
        ["add"] = new[] { "افزودن", "Add" },
        ["saveEdit"] = new[] { "ذخیره‌ی ویرایش", "Save changes" },
        ["delete"] = new[] { "حذف", "Delete" },
        ["import"] = new[] { "Import", "Import" },
        ["export"] = new[] { "Export", "Export" },
        ["close"] = new[] { "بستن", "Close" },
        ["nameRequired"] = new[] { "نام را وارد کنید.", "Enter a name." },
        ["nameExists"] = new[] { "در لیست شخصی، DNS دیگری با این نام وجود دارد.", "Another DNS with this name already exists in your list." },
        ["added"] = new[] { "DNS به لیست شخصی اضافه شد.", "DNS added to your list." },
        ["saved"] = new[] { "تغییرات ذخیره شد.", "Changes saved." },
        ["deleteAsk"] = new[] { "«{0}» از لیست شخصی حذف شود؟", "Delete \"{0}\" from your list?" },
        ["deleteTitle"] = new[] { "حذف DNS", "Delete DNS" },
        ["deleted"] = new[] { "DNS حذف شد.", "DNS deleted." },
        ["noValidInFile"] = new[] { "هیچ DNS معتبری در فایل پیدا نشد.", "No valid DNS was found in the file." },
        ["importDone"] = new[] { "Import انجام شد: {0} مورد جدید، {1} مورد بروزرسانی.", "Import finished: {0} new, {1} updated." },
        ["jsonInvalid"] = new[] { "فایل JSON معتبر نیست: ", "Invalid JSON file: " },
        ["exported"] = new[] { "{0} مورد Export شد.", "{0} item(s) exported." },
        ["fileSaveError"] = new[] { "خطا در ذخیره‌ی فایل: ", "Failed to save the file: " },
        ["customSaveError"] = new[] { "خطا در ذخیره‌ی DNS_Custom.json: ", "Failed to save DNS_Custom.json: " },
        ["aboutDev"] = new[] { "توسعه دهنده : YasserDivar", "Developer : YasserDivar" },
        ["aboutDesc"] = new[] { "DNSphere ابزاری برای مشاهده و تنظیم سریع DNS روی کارت‌های شبکه است.\r\n\r\n• نمایش کارت‌های شبکه‌ی فعال و غیرفعال\r\n• انتخاب خودکار کارت متصل به اینترنت\r\n• لیست DNSهای عمومی با بروزرسانی آنلاین\r\n• تست واقعی پاسخ‌دهی DNS و انتخاب بهترین\r\n• مدیریت لیست DNS شخصی (Import و Export)\r\n• بازگشت به DNS قبلی و Tray\r\n• پاک‌سازی کش DNS (Flush DNS)", "DNSphere is a tool for viewing and quickly changing DNS on your network adapters.\r\n\r\n• Active and inactive adapters\r\n• Auto-selects the connected adapter\r\n• Public DNS list with online updates\r\n• Real DNS response test and best-DNS pick\r\n• Personal DNS list (Import / Export)\r\n• Restore previous DNS and system tray\r\n• Flush the DNS cache" },
        ["checkUpdate"] = new[] { "بررسی بروزرسانی", "Check for updates" },
        ["checking"] = new[] { "در حال بررسی بروزرسانی...", "Checking for updates..." },
        ["upToDate"] = new[] { "شما از آخرین نسخه استفاده می‌کنید.", "You are using the latest version." },
        ["newVersion"] = new[] { "نسخه‌ی جدید {0} در دسترس است.", "A new version {0} is available." },
        ["updateFailed"] = new[] { "بررسی بروزرسانی ناموفق بود: ", "Update check failed: " },
        ["openDownload"] = new[] { "دانلود نسخه‌ی جدید", "Download the update" },
        ["trayShow"] = new[] { "نمایش DNSphere", "Show DNSphere" },
        ["trayQuick"] = new[] { "اعمال سریع DNS", "Quick apply DNS" },
        ["trayDhcp"] = new[] { "DNS خودکار (DHCP)", "Auto DNS (DHCP)" },
        ["trayFlush"] = new[] { "پاک‌سازی کش DNS", "Flush DNS cache" },
        ["trayClose"] = new[] { "بستن به Tray", "Close to tray" },
        ["trayStartup"] = new[] { "اجرا با ویندوز", "Start with Windows" },
        ["trayAutoUpdate"] = new[] { "بررسی خودکار بروزرسانی", "Check for updates on start" },
        ["trayLang"] = new[] { "English / فارسی", "English / فارسی" },
        ["trayExit"] = new[] { "خروج", "Exit" },
        ["startupFail"] = new[] { "تنظیم اجرا با ویندوز ناموفق بود.", "Could not change the start-with-Windows setting." },
        ["trayHint"] = new[] { "DNSphere در Tray در حال اجراست.", "DNSphere is running in the tray." },
        ["trayApplied"] = new[] { "DNS «{0}» روی «{1}» اعمال شد.", "DNS \"{0}\" applied to \"{1}\"." },
    };

    public static string Lang { get; private set; } = "fa";

    public static bool Rtl => Lang == "fa";

    public static event Action Changed;

    public static void Load() => Lang = AppSettings.Lang == "en" ? "en" : "fa";

    public static void Set(string lang)
    {
        lang = lang == "en" ? "en" : "fa";
        if (lang == Lang) return;
        Lang = lang;
        AppSettings.Lang = lang;
        Changed?.Invoke();
    }

    public static void Toggle() => Set(Rtl ? "en" : "fa");

    public static string T(string key) =>
        Map.TryGetValue(key, out var v) ? v[Rtl ? 0 : 1] : key;

    public static string F(string key, params object[] args) => string.Format(T(key), args);
}
