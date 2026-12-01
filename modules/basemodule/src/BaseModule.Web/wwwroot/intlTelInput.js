var errorMap_intlTelInput = [];
do_function_onDocumentReady_or_DOMContentLoaded(function () {
    localize_intlTelInput = abp.localization.getResource("BaseModule");

    // here, the index maps to the error code returned from getValidationError - see readme
    errorMap_intlTelInput = [localize_intlTelInput("Invalid number"), localize_intlTelInput("Invalid country code"), localize_intlTelInput("Too short"), localize_intlTelInput("Too long"), localize_intlTelInput("Invalid number")];
});

abp.dom.onNodeAdded(function (args) {
    args.$el.findWithSelf('[data-intltelinput="true"]:not([data-intltelinput-itialized="true"])').each(function (x, i) {

        // prevent re-initialization
        if ($('#' + i.id).data('intltelinput-itialized')) return;

        initialize_intlTelInput('#' + i.id);
    });
});

$('[data-intltelinput="true"]').each(function (x, i) {
    initialize_intlTelInput('#' + i.id);
});

function initialize_intlTelInput($selector) {
    //https://github.com/jackocnr/intl-tel-input
    //https://github.com/jackocnr/intl-tel-input#demo-and-examples

    $($selector).data('intltelinput-itialized', true);

    let input = document.querySelector($selector);
    let $name = input.name;
    if (!$(`[data-valmsg-for="${$name}"]`).length) {
        $($selector).after(`<span class="text-danger field-validation-valid" data-valmsg-for="${$name}" data-valmsg-replace="true"></span>`);
    }

    let preferredCountries = ['TR'];

    let iti = window.intlTelInput(input, {
        //initialCountry: preferredCountries[0],
        initialCountry: "auto",
        geoIpLookup: callback => {
            fetch("https://ipapi.co/json")
                .then(res => res.json())
                .then(data => callback(data.country_code))
                .catch(() => callback(preferredCountries[0]));
        },
        //onlyCountries: ["SY", "TR"],
        excludeCountries: ["IL"],
        placeholderNumberType: "MOBILE",
        separateDialCode: true,
        nationalMode: true,
        //autoHideDialCode: true,
        preferredCountries: preferredCountries,
        formatOnDisplay: true,
        customPlaceholder: function (selectedCountryPlaceholder, selectedCountryData) {
            return "e.g. " + selectedCountryPlaceholder;
        },
        loadUtils: () => import("https://cdn.jsdelivr.net/npm/intl-tel-input@25.15.0/build/js/utils.js"),
    });

    iti.promise.then(() => {

        validate_intlTelInput(iti);

        // on blur: validate
        input.addEventListener('blur', function () { validate_intlTelInput(iti); });
        // on keyup / change flag: reset
        input.addEventListener('change', function () { validate_intlTelInput(iti); });
        input.addEventListener('input', function () { validate_intlTelInput(iti); });

        //if input has  data-rule-validateintltelinput='true'  then will be validated
        if ($($selector).attr('data-rule-validateintltelinput')) {
            $.validator.addMethod("validateintltelinput", function (value, element) {
                validate_intlTelInput(iti);

                return $($selector).val().length > 0 ? iti.isValidNumber() : true;
            }, errorMap_intlTelInput[0]);
        }
    });
}

function validate_intlTelInput(iti) {
    $input = document.getElementById(iti.ui.telInput.id);
    $name = $input.name;
    $id = $input.id;

    //reset
    $input.classList.remove("error");
    $input.classList.remove("valid");
    $input.classList.remove("field-validation-error");
    $msg = $(`[data-valmsg-for="${$name}"]`);

    $msg.empty().removeClass('field-validation-valid').removeClass('field-validation-error')

    $input.value = iti.getNumber().replaceAll(' ', '').trim();

    if ($input.value) {
        if (iti.isValidNumber()) {
            $($input).attr('aria-invalid', false).addClass('valid');

            $msg.addClass('field-validation-valid');
        } else {
            $input.classList.add("error");

            $($input).attr('aria-invalid', true).addClass('field-validation-error');

            $msg.addClass('field-validation-error')
                .append(`<span id="${$id}-error" class="">${iti.getValidationError() > 4 ? errorMap_intlTelInput[0] : errorMap_intlTelInput[iti.getValidationError()]}</span>`);
        }
    }
}
