(function ($) {
    var l = abp.localization.getResource('NotificationModule');

    var _smsAppService = notificationModule.sms.sms;

    abp.ui.extensions.tableColumns.get('sms').addContributor(
        function (columnList) {
            columnList.addManyTail(
                [
                    {
                        title: l('CreationTime'),
                        data: 'creationTime',
                        dataFormat: 'datetime-formated'
                    },
                    {
                        title: l('PhoneNumber'),
                        data: 'phoneNumber',
                        dataFormat: 'phone'
                    },
                    {
                        title: l('Text'),
                        data: 'text',
                        dataFormat: 'string_30'
                    },
                    {
                        title: l('SmsStatus'),
                        data: 'status',
                        render: function (data, type, row) {
                            return l('Enum:SmsStatus.' + data);
                        }
                    },
                    {
                        title: l('Attempt'),
                        data: 'attempt',
                    },
                    {
                        orderable: false,
                        title: l('Errors'),
                        data: 'errors',
                        render: function (data, type, row) {
                            let errors = '';
                            for (var i = 0; i < data.length; i++) {
                                if (i > 0) {
                                    errors += `<br />`;
                                }
                                errors += `<span data-bs-toggle="tooltip" title="${data[i]}">${data[i].length > 30 ? (data[i].substring(0, 30) + "...") : data[i]}</span>`;
                            }
                            return errors;
                        }
                    },
                ]
            );
        },
        0 //adds as the first contributor
    );

    var _$wrapper = $('#SmsWrapper');
    var _dataTable = _$wrapper.find('table').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            ordering: true,
            order: [[0, 'desc']],
            lengthChange: true,
            lengthMenu: [25, 50, 100, 1000],
            pageLength: 25,
            pagingType: screen.width > 500 ? "simple_numbers" : "full",
            processing: true,
            serverSide: true,
            responsive: true,
            //scrollX: true,
            //scrollY: 100,
            //scrollCollapse: true,
            autoWidth: true,
            stateSave: false,
            paging: true,
            info: true,
            searching: false,
            ajax: abp.libs.datatables.createAjax(
                _smsAppService.getList, function () {
                    return {
                        filter: _$wrapper.find("input.page-search-filter-text").val(),
                        status: _$wrapper.find("#SmsFilterList_Status").val(),
                    }
                }
            ),
            fnDrawCallback: function (oSettings) { //callback fired on ajax loaded
            },
            columnDefs: abp.ui.extensions.tableColumns.get('sms').columns.toArray()
        })
    );

    _$wrapper.find("form.page-search-form").submit(function (e) {
        e.preventDefault();
        _dataTable.ajax.reloadEx();
    });
    $("#SmsFilterList_Status").change(function (e) {
        _dataTable.ajax.reloadEx();
    });

})(jQuery);
