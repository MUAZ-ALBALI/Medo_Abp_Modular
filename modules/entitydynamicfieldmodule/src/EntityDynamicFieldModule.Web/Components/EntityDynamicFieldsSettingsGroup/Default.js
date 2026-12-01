(function ($) {
    $("#EntityDynamicFieldsSettingsForm").on('submit', function (event) {
        event.preventDefault();

        if (!$(this).valid()) {
            return;
        }
        var formData = $(this).serializeFormToObject();
        var entityDynamicFieldsSettings = [];
        for (var i = 0; i < Object.keys(formData).length - 1; i++) {
            if (!formData[`[${i}]`])
                continue;
            entityDynamicFieldsSettings[i] = formData[`[${i}]`]
        }
        entityDynamicFieldModule.entityDynamicFields.entityDynamicFieldsSettings.update(entityDynamicFieldsSettings)
            .then(function (result) {
                $(document).trigger("AbpSettingSaved");
            });
    });
})(jQuery);