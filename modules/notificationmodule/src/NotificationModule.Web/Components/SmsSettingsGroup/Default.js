(function ($) {
    $("#SmsSettingsForm").on('submit', function (event) {
        event.preventDefault();

        if (!$(this).valid()) {
            return;
        }

        var formData = $(this).serializeFormToObject();
        notificationModule.sms.smsSettings.update(formData)
            .then(function (result) {
                $(document).trigger("AbpSettingSaved");
            });
    });
})(jQuery);