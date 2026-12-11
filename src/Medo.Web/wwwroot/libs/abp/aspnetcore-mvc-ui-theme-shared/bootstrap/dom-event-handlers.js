(function ($) {

    abp.dom = abp.dom || {};

    abp.dom.initializers = abp.dom.initializers || {};

    abp.dom.initializers.initializeForms = function ($forms, validate) {
        if ($forms.length) {
            $forms.each(function () {
                var $form = $(this);

                if (validate === true) {
                    $.validator.unobtrusive.parse($form);
                }

                var confirmText = $form.attr('data-confirm');
                if (confirmText) {
                    $form.submit(function (e) {
                        if (!$form.data('abp-confirmed')) {
                            e.preventDefault();
                            abp.message.confirm(confirmText).done(function (accepted) {
                                if (accepted) {
                                    $form.data('abp-confirmed', true);
                                    $form.submit();
                                    $form.data('abp-confirmed', undefined);
                                }
                            });
                        }
                    });
                }

                if ($form.attr('data-ajaxForm') === 'true') {
                    $form.abpAjaxForm();
                }
            });
        }
    };

    abp.dom.initializers.initializeScript = function ($el) {
        $el.findWithSelf('[data-script-class]').each(function () {
            var scriptClassName = $(this).attr('data-script-class');
            if (!scriptClassName) {
                return;
            }

            var scriptClass = eval(scriptClassName);
            if (!scriptClass) {
                return;
            }

            var scriptObject = new scriptClass();
            $el.data('abp-script-object', scriptObject);

            scriptObject.initDom && scriptObject.initDom($el);
        });
    }

    abp.dom.initializers.initializeToolTips = function ($tooltips) {
        for (var i = 0; i < $tooltips.length; i++) {
            new bootstrap.Tooltip($tooltips[i], {
                container: `body`
            });
        }
    }

    abp.dom.initializers.initializePopovers = function ($popovers) {
        for (var i = 0; i < $popovers.length; i++) {
            new bootstrap.Popover($popovers[i], {
                container: `body`
            });
        }
    }

    abp.dom.initializers.initializeTimeAgos = function ($timeagos) {
        abp.timeago.render($timeagos.toArray());
    }

    abp.dom.initializers.initializeAutocompleteSelects = function ($autocompleteSelects) {
        if ($autocompleteSelects.length) {
            $autocompleteSelects.each(function () {
                let $select = $(this);

                var maxResultCount = $(this).data("maxResultCount") ?? 25;// in element data-max-result-count="10"
                var onchange_reload_elid = $(this).data("onchange_reload_elid");
                var onchange_reload_elid_2 = $(this).data("onchange_reload_elid_2");

                let url = $(this).data("autocompleteApiUrl");
                let displayName = $(this).data("autocompleteDisplayProperty");
                let displayValue = $(this).data("autocompleteValueProperty");
                let itemsPropertyName = $(this).data("autocompleteItemsProperty");
                let filterParamName = $(this).data("autocompleteFilterParamName");
                let selectedText = $(this).data("autocompleteSelectedItemName");
                let parentSelector = $(this).data("autocompleteParentSelector");
                let allowClear = $(this).data("autocompleteAllowClear");
                let placeholder = $(this).data("autocompletePlaceholder");
                if (allowClear && placeholder == undefined) {
                    placeholder = " ";
                }

                if (!parentSelector && $select.parents(".modal.fade").length === 1) {
                    parentSelector = ".modal.fade";
                }
                let name = $(this).attr("name");
                let selectedTextInputName = name + "_Text";
                if (name.indexOf(".ExtraProperties[") > 0) {
                    selectedTextInputName = name.substring(0, name.length - 1) + "_Text]"
                }
                let selectedTextInput = $('<input>', {
                    type: 'hidden',
                    id: selectedTextInputName,
                    name: selectedTextInputName,
                });
                if (selectedText != "") {
                    selectedTextInput.val(selectedText);
                }
                selectedTextInput.insertAfter($select);
                $select.select2({
                    ajax: {
                        url: url,
                        delay: 250,
                        dataType: "json",
                        data: function (params) {
                            let query = {};
                            query[filterParamName] = params.term;
                            query['skipCount'] = (params.page ?? 1) == 1 ? 0 : (params.page - 1) * maxResultCount;
                            query['maxResultCount'] = maxResultCount;
                            return query;
                        },
                        processResults: function (data, params) {
                            let retVal = [];
                            let items = data;
                            if (itemsPropertyName) {
                                items = data[itemsPropertyName];
                            }

                            items.forEach(function (item, index) {
                                if (!!item.children) {
                                    retVal.push({
                                        text: item.text,
                                        children: item.children.map(chiled => ({
                                            id: chiled[displayValue],
                                            text: chiled[displayName],
                                            item: chiled
                                        }))
                                    });
                                }
                                else {
                                    retVal.push({
                                        id: item[displayValue],
                                        text: item[displayName],
                                        item: item
                                    });
                                }
                            });

                            return {
                                results: retVal,
                                pagination: {
                                    more: ((params.page ?? 1) * maxResultCount) < data.totalCount,
                                },
                            };
                        }
                    },
                    width: '100%',
                    dropdownParent: parentSelector ? $(parentSelector) : $('body'),
                    allowClear: allowClear,
                    language: abp.localization.currentCulture.cultureName,
                    placeholder: {
                        id: '-1',
                        text: placeholder
                    }
                });
                $(document).on("click", "#select2-" + $select.attr("id") + "-container " + ".select2-selection__clear", function () {
                    $select.val(null).trigger('change');
                });
                $select.on('select2:open', function (e) {
                    if ($(`[aria-controls="select2-${$select.attr('id')}-results"].select2-search__field`).length > 0)
                        $(`[aria-controls="select2-${$select.attr('id')}-results"].select2-search__field`)[0].focus();
                });
                $select.on('select2:select', function (e) {
                    selectedTextInput.val(e.params.data.text);
                    apply_selection_onchange(onchange_reload_elid, e)
                    apply_selection_onchange(onchange_reload_elid_2, e)
                });
                $select.on('select2:clear', function (e) {
                    selectedTextInput.val(e.params.data.text);
                    apply_selection_onchange(onchange_reload_elid, null)
                    apply_selection_onchange(onchange_reload_elid_2, null)
                });

                function apply_selection_onchange(onchange_reload_elid, e) {
                    if (onchange_reload_elid) {
                        $("#" + onchange_reload_elid).empty().off('select2:select').select2('destroy');

                        $("#" + onchange_reload_elid).data('autocomplete-api-url',
                            $("#" + onchange_reload_elid).data('parent_onchange_reload_baseurl') + (e ? e.params.data.id : ''));

                        let sub__onchange_reload_elid = $("#" + onchange_reload_elid).data('onchange_reload_elid');
                        let sub__onchange_reload_elid_2 = $("#" + onchange_reload_elid).data('onchange_reload_elid_2');
                        if (sub__onchange_reload_elid) {
                            apply_selection_onchange(sub__onchange_reload_elid)
                        }
                        if (sub__onchange_reload_elid_2) {
                            apply_selection_onchange(sub__onchange_reload_elid_2)
                        }
                        abp.dom.initializers.initializeAutocompleteSelects($("#" + onchange_reload_elid));
                    }
                }
            });
        }
    }

    abp.libs = abp.libs = abp.libs || {};
    abp.libs.bootstrapDatepicker = {
        packageName: "bootstrap-datepicker",
        normalizeLanguageConfig: function () {
            var language = abp.localization.getLanguagesMap(this.packageName);
            var languageConfig = $.fn.datepicker.dates[language];
            if (languageConfig && (!languageConfig.format || language !== abp.localization.currentCulture.name)) {
                languageConfig.format = abp.localization.currentCulture.dateTimeFormat.shortDatePattern.toLowerCase();
            }
        },
        getFormattedValue: function (isoFormattedValue) {
            if (!isoFormattedValue) {
                return isoFormattedValue;
            }
            return luxon
                .DateTime
                .fromISO(isoFormattedValue, {
                    locale: abp.localization.currentCulture.name
                }).toLocaleString();
        },
        getOptions: function ($input) { //$input may needed if developer wants to override this method
            return {
                todayBtn: "linked",
                autoclose: true,
                language: abp.localization.getLanguagesMap(this.packageName)
            };
        }
    };

    abp.dom.initializers.initializeDatepickers = function ($rootElement) {
        $rootElement
            .findWithSelf('input.datepicker,input[type=date][abp-data-datepicker!=false]')
            .each(function () {
                var $input = $(this);
                $input
                    .attr('type', 'text')
                    .val(abp.libs.bootstrapDatepicker.getFormattedValue($input.val()))
                    .datepicker(abp.libs.bootstrapDatepicker.getOptions($input))
                    .on('hide', function (e) {
                        e.stopPropagation();
                    });
            });
    }



    abp.dom.initializers.initializeAbpCspStyles = function ($abpCspStyles) {
        $abpCspStyles.attr("rel", "stylesheet");
    }

    abp.dom.onNodeAdded(function (args) {
        abp.dom.initializers.initializeToolTips(args.$el.findWithSelf('[data-bs-toggle="tooltip"]'));
        abp.dom.initializers.initializePopovers(args.$el.findWithSelf('[data-bs-toggle="popover"]'));
        abp.dom.initializers.initializeTimeAgos(args.$el.findWithSelf('.timeago'));
        abp.dom.initializers.initializeDatepickers($(args.$el));
        abp.dom.initializers.initializeForms(args.$el.findWithSelf('form'), true);
        abp.dom.initializers.initializeScript(args.$el);
        abp.dom.initializers.initializeAutocompleteSelects(args.$el.findWithSelf('.auto-complete-select'));
        abp.dom.initializers.initializeAbpCspStyles(args.$el.findWithSelf("link[abp-csp-style]"));

        args.$el.findWithSelf('[select2="true"]').each(function (x, i) {
            let parentSelector = null;
            if (!parentSelector && $(this).parents(".modal.fade").length === 1) {
                parentSelector = ".modal.fade";
            }
            $(this).select2({
                width: '100%',
                dropdownParent: parentSelector ? $(parentSelector) : $('body'),
                language: abp.localization.currentCulture.cultureName,
            });
        });
    });

    abp.dom.onNodeRemoved(function (args) {
        args.$el.findWithSelf('[data-bs-toggle="tooltip"]').each(function () {
            $('#' + $(this).attr('aria-describedby')).remove();
        });
        abp.timeago.cancel(args.$el.findWithSelf('[timeago-id]').toArray());

        args.$el.findWithSelf('[select2="true"]').each(function () {
            let parentSelector = null;
            if (!parentSelector && $(this).parents(".modal.fade").length === 1) {
                parentSelector = ".modal.fade";
            }
            $(this).select2({
                width: '100%',
                dropdownParent: parentSelector ? $(parentSelector) : $('body'),
                language: abp.localization.currentCulture.cultureName,
            });
        });
    });

    abp.event.on('abp.configurationInitialized', function () {
        abp.libs.bootstrapDatepicker.normalizeLanguageConfig();
    });


    $(function () {
        abp.dom.initializers.initializeToolTips($('[data-bs-toggle="tooltip"]'));
        abp.dom.initializers.initializePopovers($('[data-bs-toggle="popover"]'));
        abp.dom.initializers.initializeTimeAgos($('.timeago'));
        abp.dom.initializers.initializeDatepickers($(document));
        abp.dom.initializers.initializeForms($('form'));
        abp.dom.initializers.initializeAutocompleteSelects($('.auto-complete-select'));
        $('[data-auto-focus="true"]').first().findWithSelf('input,select').focus();
        abp.dom.initializers.initializeAbpCspStyles($("link[abp-csp-style]"));

        $('[select2="true"]').each(function (x, i) {
            let parentSelector = null;
            if (!parentSelector && $(this).parents(".modal.fade").length === 1) {
                parentSelector = ".modal.fade";
            }
            $(this).select2({
                width: '100%',
                dropdownParent: parentSelector ? $(parentSelector) : $('body'),
                language: abp.localization.currentCulture.cultureName,
            });
        });
    });

})(jQuery);