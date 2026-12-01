(function ($) {
    $("#CloudflareSettingsForm").on('submit', function (event) {
        event.preventDefault();

        if (!$(this).valid()) {
            return;
        }

        var formData = $(this).serializeFormToObject();
        attachmentModule.attachments.cloudflareSettings.update(formData)
            .then(function (result) {
                $(document).trigger("AbpSettingSaved");
            });
    });
})(jQuery);