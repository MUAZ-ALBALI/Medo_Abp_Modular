(function ($) {
    var l = abp.localization.getResource('EntityDynamicFieldModule');

    var _entityDynamicFieldAppService = entityDynamicFieldModule.entityDynamicFields.entityDynamicField;
    var _updateModal = new abp.ModalManager(
        abp.appPath + 'EntityDynamicField/EntityDynamicFields/UpdateModal'
    );
    var _optionModal = new abp.ModalManager(
        abp.appPath + 'EntityDynamicField/EntityDynamicFields/OptionModal'
    );

    var optionsTypes = ["OptionButtons"];
    var childrenTypes = ["Repeater"];

    // Deepest level a field can sit at (root fields are level 1). Set by Index.cshtml from EntityDynamicFieldConsts.MaxNestingLevel.
    var maxNestingLevel = typeof RepeaterMaxNestingLevel !== 'undefined' ? RepeaterMaxNestingLevel : 5;

    var canUpdate = abp.auth.isGranted('EntityDynamicFieldModule.EntityDynamicFields.Update');
    var canDelete = abp.auth.isGranted('EntityDynamicFieldModule.EntityDynamicFields.Delete');

    // Open panels, kept across reloads. Keys: 'c:<fieldId>' for children, 'o:<fieldId>' for options.
    var _expanded = new Set();

    function escapeHtml(value) {
        return $('<div>').text(value == null ? '' : String(value)).html();
    }

    abp.ui.extensions.entityActions.get('dynamicField').addContributor(
        function (actionList) {
            return actionList.addManyTail(
                [
                    {
                        text: l('Edit'),
                        icon: 'fas fa-edit fa-lg',
                        visible: canUpdate,
                        action: function (data) {
                            _updateModal.open({
                                id: data.record.id
                            });
                        },
                    },
                    {
                        text: l('Delete'),
                        icon: 'fas fa-trash-alt fa-lg text-danger',
                        visible: canDelete,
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
                        className: '',
                        createdCell: function (td, cellData, rowData, rowIndex, colIndex) {
                            if (optionsTypes.includes(rowData.dynamicFieldType)) {
                                $(td).addClass('dt-control Options');
                            }
                        },
                        title: l('Options'),
                        defaultContent: '',
                        data: 'id',
                        render: function (data, type, row) {
                            return `<span hidden id="Options_${row.id}">${row.id}</span>`;
                        },
                    },
                    {
                        className: '',
                        createdCell: function (td, cellData, rowData, rowIndex, colIndex) {
                            if (childrenTypes.includes(rowData.dynamicFieldType)) {
                                $(td).addClass('dt-control Children');
                            }
                        },
                        title: l('Children'),
                        defaultContent: '',
                        data: 'id',
                        render: function (data, type, row) {
                            let html = `<span hidden id="Children_${row.id}">${row.id}</span>`;
                            if (childrenTypes.includes(row.dynamicFieldType)) {
                                html += ` <span class="badge bg-secondary">${countDescendants(row)}</span>`;
                            }
                            return html;
                        },
                    },
                    {
                        title: l('Code'),
                        data: 'code',
                        render: function (data) {
                            return escapeHtml(data);
                        }
                    },
                    {
                        title: l('Name'),
                        data: 'name',
                        render: function (data) {
                            return escapeHtml(data);
                        }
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
            fnDrawCallback: function (oSettings) {
                // Re-open the panels that were open before the reload.
                this.api().rows().every(function () {
                    let d = this.data();
                    if (d && (_expanded.has('c:' + d.id) || _expanded.has('o:' + d.id))) {
                        this.child(renderRootChild(d)).show();
                        $(this.node()).addClass('shown');
                    }
                });
            },
            columnDefs: abp.ui.extensions.tableColumns.get('dynamicField').columns.toArray()
        })
    );

    function reload() {
        _dataTable.ajax.reloadEx();
    }

    $('.CreateEntityDynamicField').click(function (e) {
        e.preventDefault();
        _updateModal.open({ EntityName: EntityName, DynamicFieldType: $(this).data('type') });
    });

    _$wrapper.find("form.page-search-form").submit(function (e) {
        e.preventDefault();
        reload();
    });
    $("#DynamicFieldsFilterList_EntityName").change(function (e) {
        EntityName = $(this).val();
        _expanded.clear();
        reload();
    });

    // Reorder root fields (DataTables RowReorder).
    _dataTable.on('row-reorder', function (e, diff, edit) {
        let arr = [];

        for (var i = 0, ien = diff.length; i < ien; i++) {
            var rowData = _dataTable.row(diff[i].oldPosition).data();

            arr.push({
                id: rowData.id,
                order: _dataTable.page.info().start + diff[i].newPosition + 1
            })
        }

        saveOrder(arr);
    });

    function saveOrder(listOrder) {
        if (!listOrder.length)
            return;

        _entityDynamicFieldAppService.postReOrderTable({
            entityName: EntityName,
            listOrder: listOrder
        }).then(function () {
            reload();
            abp.notify.success(l('SuccessfullyReordered'));
        });
    }

    /////////////////////////////////////////Tree helpers/////////////////////////////////////////

    function countDescendants(field) {
        let count = 0;
        (field.children || []).forEach(function (child) {
            count += 1 + countDescendants(child);
        });
        return count;
    }

    function rerenderOpenRows() {
        _dataTable.rows().every(function () {
            if (this.child.isShown())
                this.child(renderRootChild(this.data())).show();
        });
    }

    function renderRootChild(d) {
        if (optionsTypes.includes(d.dynamicFieldType))
            return renderOptionsPanel(d);
        if (childrenTypes.includes(d.dynamicFieldType))
            return renderChildrenPanel(d, 1);
        return `<div class="text-center">` + l('Info:DoesNotSupportValues') + `</div>`;
    }

    // Root row: toggle the options or children panel.
    _$wrapper.find('tbody').on('click', 'td.dt-control.Options, td.dt-control.Children', function () {
        let tr = $(this).closest('tr');
        let row = _dataTable.row(tr);
        let d = row.data();
        let key = ($(this).hasClass('Options') ? 'o:' : 'c:') + d.id;

        if (row.child.isShown()) {
            row.child.hide();
            tr.removeClass('shown');
            _expanded.delete(key);
        }
        else {
            _expanded.add(key);
            row.child(renderRootChild(d)).show();
            tr.addClass('shown');
        }
    });

    /////////////////////////////////////////Options/////////////////////////////////////////

    function renderOptionsPanel(d) {
        let content = `<div class="card mb-2">
                            <div class="card-body">
                                <div class="d-flex justify-content-between my-1">
                                    <h5>${l('Options')} <small class="text-muted">(${escapeHtml(d.name)})</small></h5>`;
        if (canUpdate) {
            content += `<button class="btn btn-primary btn-sm CreateOption" data-fieldid="${d.id}" type="button"><i class="fa fa-plus"></i></button>`;
        }
        content += `</div>
                    <table class="table table-vcenter text-center table-hover table-bordered mb-0">`;

        let options = (d.dynamicFieldOptions || []).filter(x => !x.isDeleted);
        if (options.length > 0) {
            content += `<tr>
                            <th>${l('Option')}</th>
                            <th></th>
                        </tr>`;

            $.each(options, function (index, x) {
                content += `
                    <tr>
                        <td>${escapeHtml(x.option)}</td>
                        <td class="text-center">
                            <div class="btn-group">`;

                if (canUpdate) {
                    content += `<button type="button" class="btn btn-sm btn-alt-secondary UpdateOption" data-fieldid="${d.id}" data-id="${x.optionId}" title="${l('Edit')}"><i class="fas fa-edit"></i></button>`;
                    content += `<button type="button" class="btn btn-sm btn-alt-danger DeleteOption" data-fieldid="${d.id}" data-id="${x.optionId}" title="${l('Delete')}"><i class="fas fa-trash-alt"></i></button>`;
                }

                content += `</div>
                        </td>
                    </tr>`;
            });
        } else {
            content += '<tr><td>' + l('Info:ThereIsNoValues') + '</td></tr>';
        }
        content += `</table>
                    </div>
                </div>`;
        return content;
    }

    _$wrapper.on('click', '.CreateOption', function () {
        _optionModal.open({ fieldId: $(this).data('fieldid') });
    });
    _$wrapper.on('click', '.UpdateOption', function () {
        _optionModal.open({ fieldId: $(this).data('fieldid'), id: $(this).data('id') });
    });
    _$wrapper.on('click', '.DeleteOption', function () {
        let id = $(this).data('id');
        let fieldId = $(this).data('fieldid');

        abp.message.confirm(l('AreYouSureToDelete'))
            .then(function (confirmed) {
                if (confirmed) {
                    _entityDynamicFieldAppService
                        .deleteOption(fieldId, id)
                        .then(function () {
                            abp.notify.success(l('SuccessfullyDeleted'));
                            reload();
                        });
                }
            });
    });

    _optionModal.onResult(function (x, response) {
        _expanded.add('o:' + response.xhr.responseJSON.fieldId);
        reload();
        abp.notify.success(l('SavedSuccessfully'));
    });

    /////////////////////////////////////////Children (nested Repeaters)/////////////////////////////////////////

    // Renders the children of a Repeater. "level" is the level of the Repeater itself (root = 1);
    // its children sit at level + 1. Child Repeaters can be expanded in place, down to maxNestingLevel.
    function renderChildrenPanel(d, level) {
        let children = (d.children || []).slice().sort((a, b) => a.order - b.order);
        let childLevel = level + 1;
        let canDrag = canUpdate && children.length > 1;
        let columnCount = canDrag ? 6 : 5;

        let $dropdown = '';
        if (canUpdate && childLevel <= maxNestingLevel && $('#CreateEntityDynamicFieldDropdown').length) {
            let dropdown = $('#CreateEntityDynamicFieldDropdown').clone().removeAttr('id');
            dropdown.find('.dropdown-toggle span').remove();
            dropdown.find('.CreateEntityDynamicField').removeClass('CreateEntityDynamicField').addClass('CreateChildren').attr('data-fieldid', d.id);
            if (childLevel >= maxNestingLevel) {
                // A Repeater at the deepest level could not hold any field, so don't offer it.
                dropdown.find('.CreateChildren').filter(function () {
                    return childrenTypes.includes($(this).attr('data-type'));
                }).remove();
            }
            $dropdown = dropdown.prop('outerHTML');
        }

        let content = `<div class="card mb-2 dyn-children-panel" data-level="${level}">
                        <div class="card-body">
                            <div class="d-flex justify-content-between align-items-center my-1">
                                <h5 class="mb-0">${l('ChildrenOf{0}', escapeHtml(d.name))}
                                    <small class="text-muted">(${l('Level')} ${childLevel}/${maxNestingLevel})</small>
                                </h5>
                                ${$dropdown}
                            </div>
                            <table class="table table-vcenter text-center table-hover table-bordered mt-2 mb-0">`;

        if (children.length > 0) {
            content += `<thead><tr>
                            ${canDrag ? '<th></th>' : ''}
                            <th>${l('Code')}</th>
                            <th>${l('Name')}</th>
                            <th>${l('DynamicFieldType')}</th>
                            <th>${l('IsRequired')}</th>
                            <th></th>
                        </tr></thead>
                        <tbody class="dyn-children-body" data-parentid="${d.id}">`;

            $.each(children, function (index, x) {
                let isRepeater = childrenTypes.includes(x.dynamicFieldType);
                let hasOptions = optionsTypes.includes(x.dynamicFieldType);
                let childrenOpen = isRepeater && _expanded.has('c:' + x.id);
                let optionsOpen = hasOptions && _expanded.has('o:' + x.id);

                content += `<tr class="dyn-child-row" data-id="${x.id}">`;
                if (canDrag) {
                    content += `<td class="dyn-drag-handle" title="${l('DragToReorder')}"><i class="fas fa-grip-vertical"></i></td>`;
                }
                content += `<td>${escapeHtml(x.code)}</td>
                            <td>${escapeHtml(x.name)}</td>
                            <td>${l('DynamicFieldType.' + x.dynamicFieldType)}</td>
                            <td>${abp.libs.datatables.defaultRenderers['bool'](x.isRequired)}</td>
                            <td class="text-center">
                                <div class="btn-group">`;

                if (isRepeater) {
                    content += `<button type="button" class="btn btn-sm btn-alt-secondary ToggleChildren ${childrenOpen ? 'active' : ''}" data-id="${x.id}" title="${l('Children')}"><i class="fas fa-sitemap"></i> <span class="badge bg-secondary">${countDescendants(x)}</span></button>`;
                }
                if (hasOptions) {
                    content += `<button type="button" class="btn btn-sm btn-alt-secondary ToggleOptions ${optionsOpen ? 'active' : ''}" data-id="${x.id}" title="${l('Options')}"><i class="fas fa-list"></i></button>`;
                }
                if (canUpdate) {
                    content += `<button type="button" class="btn btn-sm btn-alt-secondary UpdateChildren" data-id="${x.id}" title="${l('Edit')}"><i class="fas fa-edit"></i></button>`;
                }
                if (canDelete) {
                    content += `<button type="button" class="btn btn-sm btn-alt-danger DeleteChildren" data-id="${x.id}" title="${l('Delete')}"><i class="fas fa-trash-alt"></i></button>`;
                }

                content += `</div>
                            </td>
                        </tr>`;

                if (childrenOpen) {
                    content += `<tr class="dyn-nested-row" data-for="${x.id}"><td colspan="${columnCount}">${renderChildrenPanel(x, childLevel)}</td></tr>`;
                }
                if (optionsOpen) {
                    content += `<tr class="dyn-nested-row" data-for="${x.id}"><td colspan="${columnCount}">${renderOptionsPanel(x)}</td></tr>`;
                }
            });

            content += `</tbody>`;
        } else {
            content += '<tr><td>' + l('Info:ThereIsNoValues') + '</td></tr>';
        }

        if (childLevel > maxNestingLevel) {
            content += `<tr><td colspan="${columnCount}" class="text-muted">${l('Info:MaxNestingLevelReached')}</td></tr>`;
        }

        content += `</table>
                    </div>
                </div>`;
        return content;
    }

    _$wrapper.on('click', '.CreateChildren', function (e) {
        e.preventDefault();
        _updateModal.open({ entityName: EntityName, parentId: $(this).attr('data-fieldid'), dynamicFieldType: $(this).attr('data-type') });
    });
    _$wrapper.on('click', '.UpdateChildren', function () {
        _updateModal.open({ id: $(this).data('id') });
    });
    _$wrapper.on('click', '.DeleteChildren', function () {
        let id = $(this).data('id');

        abp.message.confirm(l('AreYouSureToDelete'))
            .then(function (confirmed) {
                if (confirmed) {
                    _entityDynamicFieldAppService
                        .delete(id)
                        .then(function () {
                            _expanded.delete('c:' + id);
                            _expanded.delete('o:' + id);
                            abp.notify.success(l('SuccessfullyDeleted'));
                            reload();
                        });
                }
            });
    });
    _$wrapper.on('click', '.ToggleChildren, .ToggleOptions', function () {
        let key = ($(this).hasClass('ToggleOptions') ? 'o:' : 'c:') + $(this).data('id');
        if (_expanded.has(key))
            _expanded.delete(key);
        else
            _expanded.add(key);
        rerenderOpenRows();
    });

    _updateModal.onResult(function (x, response) {
        let field = response.xhr.responseJSON.field;
        if (field.parentId) {
            // Keep the parent's panel (and the new Repeater's own panel) open after the reload.
            _expanded.add('c:' + field.parentId);
        }
        reload();
        abp.notify.success(l('SavedSuccessfully'));
    });

    /////////////////////////////////////////Drag and drop reordering of children/////////////////////////////////////////
    // Rows can only be moved among their siblings (same tbody). A row moves together with its open nested panels.

    var _dragRow = null;
    var _dragStartOrder = null;

    function rowGroup(row) {
        let id = $(row).attr('data-id');
        let group = [row];
        let next = row.nextElementSibling;
        while (next && $(next).hasClass('dyn-nested-row') && $(next).attr('data-for') == id) {
            group.push(next);
            next = next.nextElementSibling;
        }
        return group;
    }

    function siblingIds(tbody) {
        return $(tbody).children('tr.dyn-child-row').map(function () { return $(this).attr('data-id'); }).get();
    }

    _$wrapper.on('mousedown', '.dyn-drag-handle', function () {
        $(this).closest('tr.dyn-child-row').attr('draggable', 'true');
    });
    _$wrapper.on('mouseup', '.dyn-drag-handle', function () {
        $(this).closest('tr.dyn-child-row').removeAttr('draggable');
    });

    _$wrapper.on('dragstart', 'tr.dyn-child-row', function (e) {
        if ($(this).attr('draggable') !== 'true')
            return;
        e.stopPropagation();
        _dragRow = this;
        _dragStartOrder = siblingIds(this.parentNode).join(',');
        e.originalEvent.dataTransfer.effectAllowed = 'move';
        e.originalEvent.dataTransfer.setData('text/plain', $(this).attr('data-id'));
        $(this).addClass('dyn-dragging');
    });

    _$wrapper.on('dragover', 'tr.dyn-child-row', function (e) {
        if (!_dragRow || this === _dragRow || this.parentNode !== _dragRow.parentNode)
            return;
        e.preventDefault();
        e.stopPropagation();
        e.originalEvent.dataTransfer.dropEffect = 'move';

        let rect = this.getBoundingClientRect();
        let before = e.originalEvent.clientY < rect.top + rect.height / 2;
        let group = rowGroup(_dragRow);

        if (before) {
            $(this).before(group);
        } else {
            let targetGroup = rowGroup(this);
            $(targetGroup[targetGroup.length - 1]).after(group);
        }
    });

    _$wrapper.on('drop', 'tr.dyn-child-row', function (e) {
        if (_dragRow) {
            e.preventDefault();
            e.stopPropagation();
        }
    });

    _$wrapper.on('dragend', 'tr.dyn-child-row', function (e) {
        if (!_dragRow)
            return;
        e.stopPropagation();

        let tbody = _dragRow.parentNode;
        $(_dragRow).removeClass('dyn-dragging').removeAttr('draggable');
        _dragRow = null;

        let ids = siblingIds(tbody);
        if (ids.join(',') === _dragStartOrder)
            return;

        saveOrder(ids.map(function (id, index) {
            return { id: id, order: index + 1 };
        }));
    });

})(jQuery);
