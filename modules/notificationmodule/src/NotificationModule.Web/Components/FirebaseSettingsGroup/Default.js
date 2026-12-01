(function ($) {
    $("#FirebaseSettingsForm").on('submit', function (event) {
        event.preventDefault();

        if (!$(this).valid()) {
            return;
        }

        var formData = $(this).serializeFormToObject();
        notificationModule.firebase.firebaseSettings.update(formData)
            .then(function (result) {
                $(document).trigger("AbpSettingSaved");
            });
    });
})(jQuery);