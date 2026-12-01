var fine_localization = abp.localization.getResource("AttachmentModule");

var fine_uploader_template = '';

function initFineUploader(elementId, inputUuids_name, ownerId, attachmentOwner, isGranted_Upload, isGranted_Delete, onComplete, onDeleteComplete, thumbnailSize,
    acceptFiles_string, allowedExtensions_string, itemLimit, sizeLimit, label) {

    acceptFiles_string ??= abp.setting.get('AttachmentSettings.Limitation.' + attachmentOwner + '.AcceptFiles');
    let acceptFiles = acceptFiles_string.length == 0 ? [] : acceptFiles_string.split(',');

    allowedExtensions_string ??= abp.setting.get('AttachmentSettings.Limitation.' + attachmentOwner + '.AllowedExtensions');
    let allowedExtensions = allowedExtensions_string.length == 0 ? [] : allowedExtensions_string.split(',').map(x => x.split('.')[1]);
    
    itemLimit ??= abp.setting.getInt('AttachmentSettings.Limitation.' + attachmentOwner + '.ItemLimit') ?? 1;
    sizeLimit ??= abp.setting.getInt('AttachmentSettings.Limitation.' + attachmentOwner + '.SizeLimit') ?? null;

    var options = {
        element: document.querySelector(`#${elementId}`),
        template: ``,
        request: {
            endpoint: `/api/attachment-module/fine/upload`,
            params: {
                ownerId: ownerId,
                attachmentOwner: attachmentOwner,
            }
        },
        session: {
            endpoint: `/api/attachment-module/fine/files`,
            params: {
                ownerId: ownerId,
                attachmentOwner: attachmentOwner,
            }
        },
        deleteFile: {
            enabled: isGranted_Delete, // defaults to false
            forceConfirm: true,
            method: "POST",
            endpoint: `/api/attachment-module/fine/delete/${attachmentOwner}`
        },
        callbacks: {
            onComplete: function (id, fileName, response, xhr) {
                //console.log(this.getRemainingAllowedItems());
                //console.log(this.getUuid(id));

                var fileItem = this.getItemByFileId(id);

                if (response.success) {
                    //preview eye
                    $(qq(fileItem).getByClass("qq-file-info")[0]).append(preview_eye(('lightbox-' + elementId), response.filePath, response.fileName, response.fileType));

                    if (inputUuids_name != null) {
                        $('#' + elementId).append($(`<input name="${inputUuids_name}" id="${this.getUuid(id)}" type="hidden" />`).val(response.uuid));
                    }

                    if (onComplete !== "undefined" && onComplete != null) {
                        onComplete(id, fileName, response, xhr);
                    }
                }
            },
            onSessionRequestComplete: function (response, success, xhr) {
                if (response.success == false) {
                    abp.message.warn(response.message);
                } else {
                    $.each(qq($("#" + elementId + " .qq-upload-list-selector.qq-upload-list")[0]).children(), function (i, row) {
                        if ($('#' + elementId + ' [name="' + inputUuids_name + '"][id="' + response[i].uuid + '"]').length == 0)
                            $('#' + elementId).append($(`<input name="${inputUuids_name}" id="${response[i].uuid}" type="hidden" />`).val(response[i].uuid));

                        //preview eye
                        $(qq(row).getByClass("qq-file-info")[0]).append(
                            preview_eye(('lightbox-' + elementId), response[i].filePath, response[i].name, response[i].fileType));
                    });
                }
            },
            onSubmitDelete: function (id) {
                this.setDeleteFileParams({ id: $('#' + this.getUuid(id)).val() }, id);
            },
            onDeleteComplete: function (id, xhr, isError) {
                //console.log(this.getRemainingAllowedItems());
                //console.log(this.getUuid(id));

                if (inputUuids_name != null) {
                    $('#' + this.getUuid(id)).remove();
                }

                if (onDeleteComplete !== "undefined" && onDeleteComplete != null) {
                    onDeleteComplete(id, xhr, isError);
                }
            },
            onError: function (id, name, errorReason, xhrOrXdr) {
                //alert(qq.format("Error on file number {} - {}.  Reason: {}", id, name, errorReason));
            }
        },
        thumbnails: {
            placeholders: {
                waitUntilResponse: true,
                waitingPath: 'https://raw.githubusercontent.com/recca0120/upload/master/docs/demo/js/fine-uploader/placeholders/waiting-generic.png',
                notAvailablePath: 'https://raw.githubusercontent.com/recca0120/upload/master/docs/demo/js/fine-uploader/placeholders/not_available-generic.png'
            }
        },
        //scaling: {
        //    sizes: [
        //        { name: "small", maxSize: 100 },
        //        { name: "medium", maxSize: 1000 }
        //    ]
        //},
        validation: {
            ///////////////////////////////////////////////////////////////////////////////////////////////
            //audio/*, video/*, image/*

            //audio:
            //opus, flac, webm, weba, wav, ohh, m4a, mp3, oga, mid, amr, aiff, wma, au, aac
            //video:
            //ogm, wmv, mpg, webm, ogv, mov, asx, mpeg, mp4, m4v, avi
            //image:
            //xbm, tif, pjp, svgz, jpg, jpeg, ico, tiff, gif, svg, jfif, webp, png, bmp, pjpeg, avif
            ///////////////////////////////////////////////////////////////////////////////////////////////

            acceptFiles: acceptFiles, //audio/*, video/*, image/*,
            allowedExtensions: allowedExtensions,
            itemLimit: itemLimit,
            sizeLimit: sizeLimit //ex: 50 kB => 50 * 1024 bytes => 51200
        },
        showMessage: function (message) {
            abp.message.warn(message);
        }
        //,debug: true
    };

    if (fine_uploader_template == '') {
        fetch(`/fine-uploader/fine-uploader-template.html?${elementId}`)//to be not cached
            .then(response => response.text())
            .then(function (html) {
                fine_uploader_template = html;

                setOptionTemplateAndInit();
            });
    } else {
        setOptionTemplateAndInit();
    }

    function setOptionTemplateAndInit() {
        var _parser = new DOMParser();
        var _doc = _parser.parseFromString(fine_uploader_template, "text/html");
        let _template = _doc.querySelector('script[type="text/template"]');

        _template.id = 'qq-template-' + elementId;
        _template.innerHTML = _template.innerHTML
            .replaceAll('${label}', label || fine_localization('AttachmentOwner.' + attachmentOwner))
            .replaceAll('${itemLimit}', itemLimit)
            .replaceAll('${allowedExtensions}', allowedExtensions.length > 0 ? allowedExtensions.toString() : "All Types")
            .replaceAll('${thumbnailSize}', thumbnailSize);

        if (isGranted_Upload) {
            _template.innerHTML = _template.innerHTML
                .replaceAll('<!--{Upload}', '').replaceAll('{Upload}-->', '');
        }

        options.template = _template;

        let uploader = new qq.FineUploader(options);

        $('#' + elementId).magnificPopup({
            delegate: 'a.img-lightbox.preview-eye',
            mainClass: 'mfp-file-preview-popup',
            gallery: {
                enabled: true
            },
            image: {
                titleSrc: function (item) {
                    return item.el.attr('data-title') || '';
                }
            },
            iframe: {
                markup: '<div class="mfp-iframe-scaler">' +
                    '<div class="mfp-close"></div>' +
                    '<iframe class="mfp-iframe" src="" frameborder="0" allowfullscreen></iframe>' +
                    '<div class="mfp-title"></div>' +
                    '</div>'
            },
            callbacks: {
                change: function (item) {
                    if (item.type === 'iframe') {
                        this.content.find('.mfp-title').text(item.el.attr('data-title') || '');
                    }
                }
            }
        });
    }

    function preview_eye(lbGroup, filePath, fileName, fileType) {
        const isImage = Number(fileType) === 20;
        const extension = getFileExtension(fileName) || getFileExtension(filePath);
        const popupSource = getPreviewSource(filePath, extension);
        const link = $('<a>', {
            href: filePath,
            target: '_blank',
            class: 'img-lightbox preview-eye ' + (isImage ? 'mfp-image' : 'mfp-iframe'),
            'data-mfp-src': popupSource,
            'data-title': fileName || '',
            'data-bs-trigger': 'hover',
            title: 'View',
            'aria-label': 'View ' + (fileName || 'file')
        }).append($('<i>', { class: 'fa fa-eye', 'aria-hidden': 'true' }));

        if (lbGroup != null) {
            link.attr('data-lightbox', lbGroup);
        }

        return link.tooltip();
    }

    function getFileExtension(fileNameOrPath) {
        const pathWithoutQuery = (fileNameOrPath || '').split(/[?#]/)[0];
        const lastDotIndex = pathWithoutQuery.lastIndexOf('.');

        return lastDotIndex === -1 ? '' : pathWithoutQuery.substring(lastDotIndex).toLowerCase();
    }

    function getPreviewSource(filePath, extension) {
        const officeExtensions = ['.doc', '.docx', '.xls', '.xlsx', '.ppt', '.pptx', '.odt', '.ods', '.odp'];

        if (!officeExtensions.includes(extension)) {
            return filePath;
        }

        // Office documents are not rendered by browsers themselves. Office Online can render a
        // public document URL, while the anchor's href remains the original file for downloading.
        return 'https://view.officeapps.live.com/op/embed.aspx?src=' +
            encodeURIComponent(new URL(filePath, window.location.origin).href);
    }
};
