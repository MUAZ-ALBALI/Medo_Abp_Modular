(function ($) {
    var l = abp.localization.getResource('AttachmentModule');

    $("#AttachmentsSettingsForm").on('submit', function (event) {
        event.preventDefault();

        if (!$(this).valid()) {
            return;
        }
        var formData = $(this).serializeFormToObject();
        var attachmentsSettings = [];
        for (var i = 0; i < Object.keys(formData).length - 1; i++) {
            if (!formData[`[${i}]`])
                continue;
            attachmentsSettings[i] = formData[`[${i}]`]
        }

        attachmentModule.attachments.attachmentsSettings.update(attachmentsSettings)
            .then(function (result) {
                $(document).trigger("AbpSettingSaved");
            });
    });

    $('[name$="].AllowWatermark"]').change(function () {
        if (this.checked)
            $(`.Watermark_Settings[data-index='${$(this).data('index')}']`).show();
        else
            $(`.Watermark_Settings[data-index='${$(this).data('index')}']`).hide();
    });

    $('.ProcessFiles').click(function () {
        let _button = $(this);
        let owner = _button.data('attachment-owner');

        abp.message.confirm(l("All files will be Re-Processed"), l("AreYouSure"), function (isConfirmed) {
            if (!isConfirmed)
                return;

            attachmentModule.attachments.attachmentsSettings.processFiles(owner)
                .then(function (result) {
                    _button.attr('disabled', true);
                    $(`.ProcessFiles-message[data-attachment-owner="${owner}"]`).html(result);
                });
        });
    });

})(jQuery);