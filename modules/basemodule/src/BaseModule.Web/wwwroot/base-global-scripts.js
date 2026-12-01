Array.prototype.shuffle = function () {
    var i = this.length, j, temp;
    if (i == 0) return this;
    while (--i) {
        j = Math.floor(Math.random() * (i + 1));
        temp = this[i];
        this[i] = this[j];
        this[j] = temp;
    }
    return this;
}
Array.prototype.remove = function () {
    var what, a = arguments, L = a.length, ax;
    while (L && this.length) {
        what = a[--L];
        while ((ax = this.indexOf(what)) !== -1) {
            this.splice(ax, 1);
        }
    }
    return this;
};

function safeJsonStringify(value) {
    try {
        const parsed = JSON.parse(value);
        return JSON.stringify(parsed, null, 3);
    } catch {
        return value; // return original string if not JSON
    }
}

$(function () {
    var $extend_validator_localizer = abp.localization.getResource('BaseModule');
    $.extend($.validator, {
        messages: {
            required: $extend_validator_localizer("This field is required."),
            remote: $extend_validator_localizer("Please fix this field."),
            email: $extend_validator_localizer("Please enter a valid email address."),
            url: $extend_validator_localizer("Please enter a valid URL."),
            date: $extend_validator_localizer("Please enter a valid date."),
            dateISO: $extend_validator_localizer("Please enter a valid date (ISO)."),
            number: $extend_validator_localizer("Please enter a valid number."),
            digits: $extend_validator_localizer("Please enter only digits."),
            equalTo: $extend_validator_localizer("Please enter the same value again."),
            maxlength: $.validator.format($extend_validator_localizer("Please enter no more than {0} characters.")),
            minlength: $.validator.format($extend_validator_localizer("Please enter at least {0} characters.")),
            rangelength: $.validator.format($extend_validator_localizer("Please enter a value between {0} and {1} characters long.")),
            range: $.validator.format($extend_validator_localizer("Please enter a value between {0} and {1}.")),
            max: $.validator.format($extend_validator_localizer("Please enter a value less than or equal to {0}.")),
            min: $.validator.format($extend_validator_localizer("Please enter a value greater than or equal to {0}.")),
            step: $.validator.format($extend_validator_localizer("Please enter a multiple of {0}."))
        },
    });
});

//function Generate_Password(buttonSelector) {
//    $(buttonSelector).click(function (e) {
//        var button = $(this);
//        var passwordInput = button.parent().find("input");
//        if (!passwordInput) {
//            return;
//        }

//        let result = [];
//        let charset_lower = "abcdefghijklmnobqrstuvwxyz";
//        let charset_upper = "ABCDEFGHIJCLMNOPQRSTUVWXYZ";
//        let charset_digit = "0123456789";
//        let charset_nonAlphanumeric = "@#$%";

//        let lower_length = abp.setting.getInt('Abp.Identity.Password.RequiredLength') -
//            (abp.setting.getBoolean('Abp.Identity.Password.RequireNonAlphanumeric') ? 1 : 0) -
//            (abp.setting.getBoolean('Abp.Identity.Password.RequireDigit') ? 1 : 0) -
//            (abp.setting.getBoolean('Abp.Identity.Password.RequireUppercase') ? 1 : 0);

//        for (var i = 0; i < lower_length; ++i) {
//            result.push(charset_lower.charAt(Math.floor(Math.random() * charset_lower.length)));
//        }

//        if (abp.setting.getBoolean('Abp.Identity.Password.RequireUppercase'))
//            result.push(charset_upper.charAt(Math.floor(Math.random() * charset_upper.length)));
//        if (abp.setting.getBoolean('Abp.Identity.Password.RequireDigit'))
//            result.push(charset_digit.charAt(Math.floor(Math.random() * charset_digit.length)));
//        if (abp.setting.getBoolean('Abp.Identity.Password.RequireNonAlphanumeric'))
//            result.push(charset_nonAlphanumeric.charAt(Math.floor(Math.random() * charset_nonAlphanumeric.length)));

//        passwordInput.val(result.shuffle().join(''));
//    });
//}