abp.libs.datatables.defaultRenderers['gender'] = function (value) {
    if (value === 'f' || value === 1) {
        return '<i class="fa fa-venus"></i>';
    } else if (value === 'm' || value === 0) {
        return '<i class="fa fa-mars"></i>';
    }
    return ''
};

abp.libs.datatables.defaultRenderers['boolean'] = function (value) {
    if (value) {
        return '<i class="fa fa-check"></i>';
    } else {
        return '<i class="fa fa-times"></i>';
    }
};
abp.libs.datatables.defaultRenderers['bool'] = function (value) {
    if (value == true) {
        return '<i class="fa fa-xl fa-check-circle text-dark"></i>';
    } else if (value == false) {
        return '<i class="fa fa-xl fa-xmark-circle text-danger"></i>';
    } else {
        return '<i class="fa fa-xl fa-minus text-info"></i>';
    }
};

abp.libs.datatables.defaultRenderers['date'] = function (value) {
    if (!value) {
        return value;
    } else {
        return abp.clock.normalizeToLocaleString(value, { year: 'numeric', month: '2-digit', day: '2-digit' });
    }
};
abp.libs.datatables.defaultRenderers['time'] = function (value) {
    if (!value) {
        return value;
    } else {
        return abp.clock.normalizeToLocaleString(value, { hour: '2-digit', minute: '2-digit'/*, second: '2-digit'*/ });
    }
};
abp.libs.datatables.defaultRenderers['datetime'] = function (value) {
    if (!value) {
        return value;
    } else {
        return abp.clock.normalizeToLocaleString(value);
    }
};
abp.libs.datatables.defaultRenderers['datetime-formated'] = function (value) {
    if (!value) {
        return value;
    } else {
        return `<span>${abp.libs.datatables.defaultRenderers['date'](value)}</span> <br> <span>${abp.libs.datatables.defaultRenderers['time'](value)}</span>`;
    }
};
abp.libs.datatables.defaultRenderers['dateTime-month'] = function (value) {
    if (value) {
        return abp.clock.normalizeToLocaleString(value, { year: 'numeric', month: 'short' })
    } else {
        return '';
    }
};

abp.libs.datatables.defaultRenderers['email'] = function (value) {
    if (value) {
        return `<a href="mailto:${value}"><bdi>${value}</bdi></a>`;
    } else {
        return '---';
    }
};
abp.libs.datatables.defaultRenderers['tel'] = function (value) {
    if (value) {
        return `<a href="tel:${value}"><bdi>${value}</bdi></a>`;
    } else {
        return '---';
    }
};

abp.libs.datatables.defaultRenderers['contactInfo'] = function (contactInfo) {
    if (contactInfo) {
        var html = '';
        html += contactInfo.phoneNumber != null ? `<a href="tel:${contactInfo.phoneNumber}"><bdi>${contactInfo.phoneNumber}</bdi></a>` : ``;
        html += contactInfo.email != null ? ` <br/> <a href="mailto:${contactInfo.email}"><bdi>${contactInfo.email}</bdi></a>` : ``;
    } else {
        html = '---';
    }

    return html;
};

abp.libs.datatables.defaultRenderers['string_30'] = function (value) {
    if (value) {
        return `<span data-bs-toggle="tooltip" title="${value}">${value.length > 30 ? (value.substring(0, 30) + "...") : value}</span>`;
    } else {
        return '---';
    }
};