(function ($) {
    var l = abp.localization.getResource('EntityDynamicFieldModule');

    var _entityDynamicFieldAppService = entityDynamicFieldModule.entityDynamicFields.entityDynamicField;
    var _updateModal = new abp.ModalManager(
        abp.appPath + 'EntityDynamicField/EntityDynamicFields/UpdateModal'
    );

    abp.ui.extensions.entityActions.get('dynamicField').addContributor(
        function (actionList) {
            return actionList.addManyTail(
                [
                    {
                        text: l('Edit'),
                        icon: 'fas fa-edit fa-lg',
                        visible: abp.auth.isGranted('EntityDynamicFieldModule.EntityDynamicFields.Update'),
                        action: function (data) {
                            _updateModal.open({
                                id: data.record.id
                            });
                        },
                    },
                    {
                        text: l('Delete'),
                        icon: 'fas fa-trash-alt fa-lg text-danger',
                        visible: abp.auth.isGranted('EntityDynamicFieldModule.EntityDynamicFields.Delete'),
                        confirmMessage: function (data) {
                            return l('AreYouSureToDelete');
                        },
                        action: function (data) {
                            _entityDynamicFieldAppService
                                .delete(data.record.id)
                                .then(function () {
                                    _dataTable.ajax.reloadEx();
                                    abp.notify.info(l('SuccessfullyDeleted'));
                                });
                        },
                    }
                ]
            );
        }
    );

    abp.ui.extensions.tableColumns.get('dynamicField').addContributor(
        function (columnList) {
            columnList.addManyTail(
                [
                    {
                        title: ' <i class="fas fa-sort"></i> ' + l('Order'),
                        data: 'order',
                        className: 'fa-sort-order text-center',
                    },
                    {
                        className: 'dt-control',
                        title: '',
                        defaultContent: '',
                        data: 'id',
                        render: function (data, type, row) {
                            return `<span hidden id="${row.id}">${row.id}</span>`;
                        },
                    },
                    {
                        title: l('Code'),
                        data: 'code',
                    },
                    {
                        title: l('Name'),
                        data: 'name',
                    },
                    {
                        orderable: false,
                        title: l('DynamicFieldType'),
                        data: 'dynamicFieldType',
                        render: function (data, type, row) {
                            return l('DynamicFieldType.' + data);
                        }
                    },
                    {
                        title: l('IsRequired'),
                        data: 'isRequired',
                        dataFormat: 'bool'
                    },
                    {
                        title: l("Actions"),
                        rowAction: {
                            isButtonGroup: true,
                            items: abp.ui.extensions.entityActions.get('dynamicField').actions.toArray()
                        }
                    },
                ]
            );
        },
        0 //adds as the first contributor
    );

    var _$wrapper = $('#EntityDynamicFieldsWrapper');
    var _dataTable = _$wrapper.find('table').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            ordering: false,
            order: [[0, 'asc']],
            rowReorder: {
                selector: 'td.fa-sort-order',
                enable: true,
                update: false
            },
            lengthChange: true,
            lengthMenu: [25, 50, 100],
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
                _entityDynamicFieldAppService.getList, function () {
                    return {
                        filter: _$wrapper.find("input.page-search-filter-text").val(),
                        entityName: _$wrapper.find("#DynamicFieldsFilterList_EntityName").val(),
                    }
                }
            ),
            fnDrawCallback: function (oSettings) { //callback fired on ajax loaded
            },
            columnDefs: abp.ui.extensions.tableColumns.get('dynamicField').columns.toArray()
        })
    );

    _updateModal.onResult(function () {
        _dataTable.ajax.reloadEx();
    });

    $('.CreateEntityDynamicField').click(function (e) {
        e.preventDefault();
        _updateModal.open({ EntityName: EntityName, DynamicFieldType: $(this).data('type') });
    });

    _$wrapper.find("form.page-search-form").submit(function (e) {
        e.preventDefault();
        _dataTable.ajax.reloadEx();
    });
    $("#DynamicFieldsFilterList_EntityName").change(function (e) {
        EntityName = $(this).val();
        _dataTable.ajax.reloadEx();
    });


    _dataTable.on('row-reorder', function (e, diff, edit) {
        let arr = [];

        for (var i = 0, ien = diff.length; i < ien; i++) {
            var rowData = _dataTable.row(diff[i].oldPosition).data();

            arr.push({
                id: rowData.id,
                order: _dataTable.page.info().start + diff[i].newPosition + 1
            })
        }

        let obj = {
            entityName: EntityName,
            listOrder: arr
        };

        _entityDynamicFieldAppService.postReOrderTable(obj).then(function () {
            _dataTable.ajax.reloadEx();
            abp.notify.success(l('SuccessfullyReordered'));
        });
    });

    /////////////////////////////////////////Options/////////////////////////////////////////

    _$wrapper.find('tbody').on('click', 'td.dt-control', function () {
        let tr = $(this).closest('tr');
        let row = _dataTable.row(tr);

        let current = row.data();

        $('.CreateOption').off('click');
        $('.UpdateOption').off('click');
        $('.DeleteOption').off('click');

        if (row.child.isShown()) {
            // This row is already open - close it
            row.child.hide();
            tr.removeClass('shown');
        }
        else {
            // Open this row
            row.child(childFormat(current)).show();
            tr.addClass('shown');

            $('.CreateOption').click(function () {
                _optionModal.open({ fieldId: $(this).data('fieldid') })
            });
            $('.UpdateOption').click(function () {
                _optionModal.open({ fieldId: $(this).data('fieldid'), id: $(this).data('id') })
            });
            $('.DeleteOption').click(function () {
                let $this = $(this);
                let id = $this.data('id');
                let fieldId = $this.data('fieldid');

                abp.message.confirm(l('AreYouSureToDelete'))
                    .then(function (confirmed) {
                        if (confirmed) {
                            _entityDynamicFieldAppService
                                .deleteOption(fieldId, id)
                                .then(function () {
                                    $this.closest('tr').remove();
                                    abp.notify.success(l('SuccessfullyDeleted'));

                                    current.dynamicFieldOptions.remove(current.dynamicFieldOptions[current.dynamicFieldOptions.findIndex(x => x.id == id)]);
                                    row.data(temp);
                                });
                        }
                    });

            });
        }
    });
    function childFormat(d) {
        let content = `<div class="text-center">` + l('Info:DoesNotSupportValues') + `</div>`;
        if (["OptionButtons"].includes(d.dynamicFieldType)) {
            content = `<div class="card">
                            <div class="card-body">
                                <div class="d-flex justify-content-between my-1">
                                    <h4>${l('Options')}</h4>
                                    <button class="btn btn-primary btn-sm CreateOption" data-fieldid="${d.id}" type="button"><i class="fa fa-plus"></i></button>
                                </div>
                                <table class="table table-vcenter js-dataTable-responsive text-center table-hover table-bordered">`;

            if (d.dynamicFieldOptions.length > 0) {
                content += `<tr>
                                <th>${l('Option')}</th>
                                <th></th>
                            </tr>`;

                $.each(d.dynamicFieldOptions, function (index, x) {
                    content += `
                        <tr>
                            <td>${x.option}</td>
                            <td class="text-center">
                                <div class="btn-group">`;

                    if (abp.auth.isGranted('EntityDynamicFieldModule.EntityDynamicFields.Update')) {
                        content += `<button type="button" class="btn btn-sm btn-alt-secondary UpdateOption" data-fieldid="${d.id}" data-id="${x.optionId}" data-bs-toggle="tooltip" title="${l('Edit')}"><i class="fas fa-edit"></i></button>`;
                        content += `<button type="button" class="btn btn-sm btn-alt-danger DeleteOption" data-fieldid="${d.id}" data-id="${x.optionId}" data-bs-toggle="tooltip" title="${l('Delete')}"><i class="fas fa-trash-alt"></i></button>`;
                    }

                    content += `</div>
                            </td>
                        </tr>`;
                })
            } else {
                content += '<tr><td>' + l('Info:ThereIsNoValues') + '</td></tr>';
            }
            content += `</table>
                        </div>
                    </div>`;
        }
        return content;
    }

    var _optionModal = new abp.ModalManager(
        abp.appPath + 'EntityDynamicField/EntityDynamicFields/OptionModal'
    );

    _optionModal.onResult(function (x, response) {
        let tr = $('#' + response.xhr.responseJSON.fieldId).closest('tr');
        $(tr).find('.dt-control').click();

        let row = _dataTable.row(tr);
        var temp = row.data();

        if (response.xhr.responseJSON.isNew)
            temp.dynamicFieldOptions.push(response.xhr.responseJSON.dynamicFieldOption);
        else
            temp.dynamicFieldOptions[temp.dynamicFieldOptions.findIndex(x => x.optionId == response.xhr.responseJSON.dynamicFieldOption.optionId)] =
                response.xhr.responseJSON.dynamicFieldOption;

        row.data(temp);

        $(tr).find('td.dt-control').click();
    });

})(jQuery);
