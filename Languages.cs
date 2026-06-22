using System.Collections.Generic;

namespace WindowsDefenderBlocker_1._0
{
    public enum Language
    {
        English,
        Arabic,
        Russian,
        French
    }

    public static class Languages
    {
        private static Language _current = Language.English;

        public static Language Current
        {
            get => _current;
            set
            {
                _current = value;
                LanguageChanged?.Invoke(null, System.EventArgs.Empty);
            }
        }

        public static event System.EventHandler LanguageChanged;

        public static string GetString(string key)
        {
            if (strings.TryGetValue(_current, out var dict) && dict.TryGetValue(key, out var value))
                return value;
            return key;
        }

        private static readonly Dictionary<Language, Dictionary<string, string>> strings = new Dictionary<Language, Dictionary<string, string>>();

        static Languages()
        {
            // English
            var english = new Dictionary<string, string>
            {
                {"btnEnableDefender", "Enable Windows Security"},
                {"btnDisableDefender", "Disable Windows Security"},
                {"btnOpenSecurityCenter", "Open Security Center"},
                {"btnMenu", "Menu..."},
                {"groupBox2", "Status"},
                {"menuOpenSecurity", "Open Windows Security Settings"},
                {"menuLanguages", "Languages"},
                {"menuAbout", "About"},
                {"menuLanguageEnglish", "English"},
                {"menuLanguageArabic", "Arabic"},
                {"menuLanguageRussian", "Russian"},
                {"menuLanguageFrench", "French"},
                {"msgTamperOnTitle", "Tamper Protection Required"},
                {"msgTamperOn", "Tamper Protection is currently ON.\n\nYou must turn it OFF manually.\nClick 'OK' to open Windows Security, then navigate to\nVirus & threat protection > Manage settings and turn off Tamper Protection.\nAfter that, click 'Disable Windows Security' again."},
                {"msgTamperOnInstruction", "\n\nSelect: Yes = Run Anyway, No = Open Security Center, Cancel = Cancel."},
                {"msgEnableSuccess", "Defender enabled successfully."},
                {"msgDisableSuccess", "Defender disabled successfully."},
                {"msgEnableFailed", "Enable failed: {0}"},
                {"msgDisableFailed", "Disable failed: {0}"},
                {"msgAbout", "Email: alialojeely@gmail.com\nGitHub: https://github.com/AliAl-ojeely\nApp version: 1.1"},
                {"msgAboutTitle", "About"},
                {"statusReady", "Ready"},
                {"statusEnabling", "Enabling Defender..."},
                {"statusDisabling", "Disabling Defender..."},
                {"statusEnabled", "Defender Enabled"},
                {"statusDisabled", "Defender Disabled"},
                {"statusEnableFailed", "Enable failed"},
                {"statusDisableFailed", "Disable failed"},
                {"msgAlreadyEnabled", "Windows Security is already enabled."},
                {"msgAlreadyDisabled", "Windows Security is already disabled."},
                {"statusTamperOffPolicy", "Tamper Protection disabled (policy)"},
                {"statusTamperOn", "Tamper Protection ON – disable manually"},
                {"aboutEmailLabel", "Email: "},
                {"aboutGitHubLabel", "GitHub: "},
                {"aboutVersion", "App version: 1.2"},
            };
            strings.Add(Language.English, english);

            // Arabic
            var arabic = new Dictionary<string, string>
            {
                {"btnEnableDefender", "تمكين أمان Windows"},
                {"btnDisableDefender", "تعطيل أمان Windows"},
                {"btnOpenSecurityCenter", "فتح مركز الأمان"},
                {"btnMenu", "...القائمة"},
                {"groupBox2", "الحالة"},
                {"menuOpenSecurity", "فتح إعدادات أمان Windows"},
                {"menuLanguages", "اللغات"},
                {"menuAbout", "حول"},
                {"menuLanguageEnglish", "الإنجليزية"},
                {"menuLanguageArabic", "العربية"},
                {"menuLanguageRussian", "الروسية"},
                {"menuLanguageFrench", "الفرنسية"},
                {"msgTamperOnTitle", "مطلوب تعطيل الحماية من العبث"},
                {"msgTamperOn", "الحماية من العبث قيد التشغيل.\n\nيجب إيقاف تشغيلها يدوياً.\nانقر 'موافق' لفتح أمان Windows، ثم انتقل إلى\nالحماية من الفيروسات والتهديدات > إدارة الإعدادات وقم بإيقاف تشغيل الحماية من العبث.\nبعد ذلك، انقر فوق 'تعطيل أمان Windows' مرة أخرى."},
                {"msgTamperOnInstruction", "\n\nاختر: نعم = تشغيل على أي حال، لا = فتح مركز الأمان، إلغاء = إلغاء."},
                {"msgEnableSuccess", "تم تمكين أمان Windows بنجاح."},
                {"msgDisableSuccess", "تم تعطيل أمان Windows بنجاح."},
                {"msgEnableFailed", "فشل التمكين: {0}"},
                {"msgDisableFailed", "فشل التعطيل: {0}"},
                {"msgAbout", "البريد الإلكتروني: alialojeely@gmail.com\nجيثب: https://github.com/AliAl-ojeely\nإصدار التطبيق: 1.1"},
                {"msgAboutTitle", "حول"},
                {"statusReady", "جاهز"},
                {"statusEnabling", "جارٍ التمكين..."},
                {"statusDisabling", "جارٍ التعطيل..."},
                {"statusEnabled", "تم التمكين"},
                {"statusDisabled", "تم التعطيل"},
                {"statusEnableFailed", "فشل التمكين"},
                {"statusDisableFailed", "فشل التعطيل"},
                {"msgAlreadyEnabled", "أمان Windows مفعّل بالفعل."},
                {"msgAlreadyDisabled", "أمان Windows معطّل بالفعل."},
                {"statusTamperOffPolicy", "الحماية من العبث معطلة (نهج المجموعة)"},
                {"statusTamperOn", "الحماية من العبث قيد التشغيل – قم بتعطيلها يدوياً"},
                {"aboutEmailLabel", "البريد الإلكتروني: "},
                {"aboutGitHubLabel", "GitHub: "},
                {"aboutVersion", "إصدار التطبيق: 1.2"},
            };
            strings.Add(Language.Arabic, arabic);

            // Russian
            var russian = new Dictionary<string, string>
            {
                {"btnEnableDefender", "Включить защитник Windows"},
                {"btnDisableDefender", "Отключить защитник Windows"},
                {"btnOpenSecurityCenter", "Открыть центр безопасности"},
                {"btnMenu", "Меню..."},
                {"groupBox2", "Статус"},
                {"menuOpenSecurity", "Открыть настройки безопасности Windows"},
                {"menuLanguages", "Языки"},
                {"menuAbout", "О программе"},
                {"menuLanguageEnglish", "Английский"},
                {"menuLanguageArabic", "Арабский"},
                {"menuLanguageRussian", "Русский"},
                {"menuLanguageFrench", "Французский"},
                {"msgTamperOnTitle", "Требуется отключить защиту от подделки"},
                {"msgTamperOn", "Защита от подделки включена.\n\nВы должны отключить её вручную.\nНажмите 'OK', чтобы открыть Центр безопасности Windows, затем перейдите в\nЗащита от вирусов и угроз > Управление настройками и отключите защиту от подделки.\nПосле этого нажмите 'Отключить защитник Windows' снова."},
                {"msgTamperOnInstruction", "\n\nВыберите: Да = Всё равно, Нет = Открыть центр безопасности, Отмена = Отмена."},
                {"msgEnableSuccess", "Защитник Windows успешно включён."},
                {"msgDisableSuccess", "Защитник Windows успешно отключён."},
                {"msgEnableFailed", "Ошибка включения: {0}"},
                {"msgDisableFailed", "Ошибка отключения: {0}"},
                {"msgAbout", "Email: alialojeely@gmail.com\nGitHub: https://github.com/AliAl-ojeely\nВерсия приложения: 1.1"},
                {"msgAboutTitle", "О программе"},
                {"statusReady", "Готов"},
                {"statusEnabling", "Включение..."},
                {"statusDisabling", "Отключение..."},
                {"statusEnabled", "Включено"},
                {"statusDisabled", "Отключено"},
                {"statusEnableFailed", "Ошибка включения"},
                {"statusDisableFailed", "Ошибка отключения"},
                {"msgAlreadyEnabled", "Безопасность Windows уже включена."},
                {"msgAlreadyDisabled", "Безопасность Windows уже отключена."},
                {"statusTamperOffPolicy", "Защита от подделки отключена (политика)"},
                {"statusTamperOn", "Защита от подделки включена – отключите вручную"},
                {"aboutEmailLabel", "Email: "},
                {"aboutGitHubLabel", "GitHub: "},
                {"aboutVersion", "Версия приложения: 1.2"},
            };
            strings.Add(Language.Russian, russian);

            // French
            var french = new Dictionary<string, string>
            {
                {"btnEnableDefender", "Activer la sécurité Windows"},
                {"btnDisableDefender", "Désactiver la sécurité Windows"},
                {"btnOpenSecurityCenter", "Ouvrir le centre de sécurité"},
                {"btnMenu", "Menu..."},
                {"groupBox2", "Statut"},
                {"menuOpenSecurity", "Ouvrir les paramètres de sécurité Windows"},
                {"menuLanguages", "Langues"},
                {"menuAbout", "À propos"},
                {"menuLanguageEnglish", "Anglais"},
                {"menuLanguageArabic", "Arabe"},
                {"menuLanguageRussian", "Russe"},
                {"menuLanguageFrench", "Français"},
                {"msgTamperOnTitle", "Protection contre les falsifications requise"},
                {"msgTamperOn", "La protection contre les falsifications est activée.\n\nVous devez la désactiver manuellement.\nCliquez sur 'OK' pour ouvrir la sécurité Windows, puis accédez à\nProtection contre les virus et menaces > Gérer les paramètres et désactivez la protection contre les falsifications.\nAprès cela, cliquez sur 'Désactiver la sécurité Windows' à nouveau."},
                {"msgTamperOnInstruction", "\n\nSélectionnez : Oui = Exécuter quand même, Non = Ouvrir le centre de sécurité, Annuler = Annuler."},
                {"msgEnableSuccess", "La sécurité Windows a été activée avec succès."},
                {"msgDisableSuccess", "La sécurité Windows a été désactivée avec succès."},
                {"msgEnableFailed", "Échec de l'activation : {0}"},
                {"msgDisableFailed", "Échec de la désactivation : {0}"},
                {"msgAbout", "Email : alialojeely@gmail.com\nGitHub : https://github.com/AliAl-ojeely\nVersion de l'application : 1.1"},
                {"msgAboutTitle", "À propos"},
                {"statusReady", "Prêt"},
                {"statusEnabling", "Activation en cours..."},
                {"statusDisabling", "Désactivation en cours..."},
                {"statusEnabled", "Activé"},
                {"statusDisabled", "Désactivé"},
                {"statusEnableFailed", "Échec de l'activation"},
                {"statusDisableFailed", "Échec de la désactivation"},
                {"msgAlreadyEnabled", "La sécurité Windows est déjà activée."},
                {"msgAlreadyDisabled", "La sécurité Windows est déjà désactivée."},
                {"statusTamperOffPolicy", "Protection contre les falsifications désactivée (stratégie)"},
                {"statusTamperOn", "Protection contre les falsifications activée – désactivez manuellement"},
                {"aboutEmailLabel", "Email : "},
                {"aboutGitHubLabel", "GitHub : "},
                {"aboutVersion", "Version de l'application : 1.2"},
            };
            strings.Add(Language.French, french);
        }
    }
}