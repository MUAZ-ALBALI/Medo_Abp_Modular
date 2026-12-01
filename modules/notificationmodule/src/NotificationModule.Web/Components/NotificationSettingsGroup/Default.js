(function ($) {
    $("#NotificationSettingsForm").on('submit', function (event) {
        event.preventDefault();

        if (!$(this).valid()) {
            return;
        }

        var formData = $(this).serializeFormToObject();
        formData.notificationSettings = [];

        for (var i = 0; i < Object.keys(formData).length - 1; i++) {
            if (!formData[`notificationSettings[${i}]`])
                continue;

            formData.notificationSettings[i] = formData[`notificationSettings[${i}]`]
            formData.notificationSettings[i].notificationSettingChannels = [];

            for (var j = 0; j < Object.keys(...formData.notificationSettings).length - 1; j++) {
                if (formData.notificationSettings[i][`notificationSettingChannels[${j}]`]) {
                    formData.notificationSettings[i].notificationSettingChannels[j] = formData.notificationSettings[i][`notificationSettingChannels[${j}]`]
                }
            }

            delete formData[`notificationSettings[${i}]`];
        }

        notificationModule.notifications.notificationSettings.update(formData)
            .then(function (result) {
                $(document).trigger("AbpSettingSaved");
            });
    });
})(jQuery);