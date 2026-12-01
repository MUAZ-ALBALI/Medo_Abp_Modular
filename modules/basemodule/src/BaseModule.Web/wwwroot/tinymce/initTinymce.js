var tinymce_useDarkMode = localStorage.getItem('lpx:appearance') == 'dark';//window.matchMedia('(prefers-color-scheme: dark)').matches;
var tinymce_isSmallScreen = window.matchMedia('(max-width: 1023.5px)').matches;

document.addEventListener('focusin', (e) => {
    if (e.target.closest(".tox-tinymce-aux, .moxman-window, .tam-assetmanager-root") !== null) {
        e.stopImmediatePropagation();
    }
});

function clearAllEditorsByClass(_selectorClass) {
    for (var i = 0; i < tinymce.editors.length; i++) {
        var editorInstance = tinymce.editors[i];
        var hasTheClass = $(editorInstance.targetElm).hasClass(_selectorClass);
        if (hasTheClass) {
            editorInstance.setContent('');
            editorInstance.save();
        }
    }
}

function init_custom_mergetags(mergeTags) {
    tinymce.PluginManager.remove('custom_mergetags');

    tinymce.PluginManager.add('custom_mergetags', function (editor) {
        // ex: of mergeTags
        // mergeTags = [
        //     { title: 'First Name', value: '{{model.first_name}}' },
        //     { title: 'Last Name', value: '{{last_name}}' },
        // ];

        function insertMergeTag(tag) {
            editor.insertContent(
                `<span class="mergetag" contenteditable="false">${tag.value}</span>`
            );
        }

        // Toolbar button with a dropdown menu
        editor.ui.registry.addMenuButton('custom_mergetags', {
            text: 'Merge Tags',
            fetch: function (callback) {
                callback(mergeTags.map((tag) => ({
                    type: 'menuitem',
                    text: tag.title,
                    onAction: () => insertMergeTag(tag)
                })));
            }
        });

        // Optional: autocomplete trigger on "{{"
        editor.ui.registry.addAutocompleter('custom_mergetags', {
            trigger: '{{',
            minChars: 0,
            fetch: (pattern) => {
                return Promise.resolve(
                    mergeTags.filter((tag) =>
                        tag.title.toLowerCase().includes(pattern.toLowerCase())
                    ).map((tag) => ({
                        type: 'autocompleteitem',
                        value: tag.value,
                        text: tag.title,
                        tag: tag
                    }))
                );
            },
            onAction: (autocompleteApi, rng, value) => {
                editor.selection.setRng(rng);
                insertMergeTag(mergeTags.find((t) => t.value === value));
                autocompleteApi.hide();
            }
        });

        return {
            getMetadata: () => ({ name: 'Merge Tags Plugin' })
        };
    });
}
function editorTinymce(selector, lang, height, attachmentOwner, ownerId, onchange_callback, mergeTags) {

    if (mergeTags)
        init_custom_mergetags(mergeTags);

    if ($(selector).length > 0) {
        tinymce.remove(selector); // remove then build   // warning may cause dublicate editor

        let config = {
            license_key: 'gpl',
            selector: selector,
            branding: true,
            promotion: false,
            theme: "silver",
            browser_spellcheck: true,
            theme_advanced_resizing: true,
            resize: 'both',
            language: lang == 'ar' ? 'ar' : (lang == 'tr' ? 'tr' : 'en'),
            language_url: lang == 'ar' ? '/tinymce/langs/ar.js' : (lang == 'tr' ? '/tinymce/langs/tr.js' : ''),
            directionality: abp.localization.currentCulture.isRightToLeft ? 'rtl' : 'ltr',

            relative_urls: false,

            //we should set "convert_urls" set to "false" (because of "relative_urls" requirement)
            //otherwise, it'll break existing links when editing message template
            convert_urls: false,

            //ensure that special chars are not encoded. For example, ä, ö and ü should NOT become "&auml;", "&ouml;" and "&uuml;"
            //Otherwise, database searches become impossible when words contain a character of this kind
            entity_encoding: "raw",

            setup: function (editor) {
                editor.on('change', function (e) {
                    editor.save();

                    if (onchange_callback)
                        onchange_callback();
                });

                editor.on('KeyDown', function (e) {
                    if ((e.keyCode == 8 || e.keyCode == 46) && editor.selection) { // delete or backspace keys
                        let selectedNode = editor.selection.getNode(); // get the selected node (element) in the editor

                        if (selectedNode) {

                            let handleDelete = false;
                            let paths = [];

                            if (selectedNode.nodeName == 'IMG') {
                                paths.push(selectedNode.src);

                                handleDelete = true;

                            } else if (selectedNode.querySelectorAll('source, img').length > 0) {

                                // Get the actual video URL
                                let sources = selectedNode.querySelectorAll('source, img');
                                sources.forEach(function (source) {
                                    if (source.src)
                                        paths.push(source.src);
                                });

                                handleDelete = true;

                            } 

                            if (handleDelete) {
                                paths.forEach(function (path) {
                                    let pathSplit = path.split('/');
                                    let attachmentOwner = pathSplit[pathSplit.length - 2];
                                    let blobId = pathSplit[pathSplit.length - 1];
                                    //console.log(attachmentOwner, blobId)

                                    // A callback that will let me invoke the deletion of the image on the server if appropriate for the image source.
                                    attachmentModule.controllers.fine.deleteByBlobId(attachmentOwner, blobId);
                                });
                            }
                        }
                    }
                });
            },

            //https://www.tiny.cloud/docs/tinymce/latest/full-featured-open-source-demo/
            plugins: [
                'accordion', 'advlist', 'anchor', 'autolink', 'autoresize', 'autosave', 'charmap', 'code',
                'codesample', 'directionality', 'emoticons', 'fullscreen', 'help', 'image',
                'importcss', 'insertdatetime', 'link', 'lists', 'media',
                'nonbreaking', 'pagebreak', 'preview', 'quickbars', 'save', 'searchreplace',
                'table', 'visualblocks', 'visualchars', 'wordcount',
            ],
            //editimage_cors_hosts: ['picsum.photos'],
            menubar: 'file edit view insert format tools table help',
            toolbar: "undo redo | custom_mergetags | accordion accordionremove | blocks fontfamily fontsize | bold italic underline strikethrough | align numlist bullist | link image | table media | lineheight outdent indent| forecolor backcolor removeformat | charmap emoticons | code fullscreen preview | save print | pagebreak anchor codesample | ltr rtl",
            ////toolbar: 'undo redo | tinymceai-chat tinymceai-quickactions tinymceai-review | blocks fontfamily fontsize | bold italic underline strikethrough | link media table mergetags | addcomment showcomments | spellcheckdialog a11ycheck typography uploadcare | align lineheight | checklist numlist bullist indent outdent | emoticons charmap | removeformat',
            autosave_ask_before_unload: true,
            autosave_interval: '30s',
            autosave_prefix: '{path}{query}-{id}-',
            autosave_restore_when_empty: false,
            autosave_retention: '2m',
            image_advtab: true,
            //link_list: [
            //    { title: 'My page 1', value: 'https://www.tiny.cloud' },
            //    { title: 'My page 2', value: 'http://www.moxiecode.com' }
            //],
            //image_list: [
            //    { title: 'My page 1', value: 'https://www.tiny.cloud' },
            //    { title: 'My page 2', value: 'http://www.moxiecode.com' }
            //],
            //image_class_list: [
            //    { title: 'None', value: '' },
            //    { title: 'Some class', value: 'class-name' }
            //],
            importcss_append: true,
            //relative_urls: true,

            //to handle insert => image
            file_picker_callback: (callback, value, meta) => {
                var input = document.createElement('input');
                input.setAttribute('type', 'file');

                input.onchange = function () {
                    var file = this.files[0];

                    tinymce_uploadFile(file, (fileUrl, mediaName) => {
                        /* Provide file and text for the link dialog */
                        if (meta.filetype === 'file') {
                            callback(fileUrl, { text: mediaName });
                        }

                        /* Provide image and alt text for the image dialog */
                        if (meta.filetype === 'image') {
                            callback(fileUrl, { alt: mediaName });
                        }

                        /* Provide alternative source and posted for the media dialog */
                        if (meta.filetype === 'media') {
                            callback(fileUrl, { alt: mediaName, poster: 'add it' });
                        }
                    });
                };

                input.click();
            },

            //to handle quickbars_selection_toolbar => quickimage
            images_upload_handler: (blobInfo, progress) => {
                return new Promise((resolve, reject) => {
                    var file = blobInfo.blob();

                    tinymce_uploadFile(file, (fileUrl, mediaName) => {
                        resolve(fileUrl);
                    });
                });
            },
            //template_cdate_format: '[Date Created (CDATE): %m/%d/%Y : %H:%M:%S]',
            //template_mdate_format: '[Date Modified (MDATE): %m/%d/%Y : %H:%M:%S]',
            height: height ?? 300,
            image_caption: true,
            quickbars_selection_toolbar: 'bold italic | quicklink h2 h3 blockquote quickimage quicktable',
            noneditable_class: 'mceNonEditable',
            toolbar_mode: 'sliding',
            contextmenu: 'link image table',
            skin: tinymce_useDarkMode ? 'oxide-dark' : 'oxide',
            content_css: tinymce_useDarkMode ? 'dark' : 'default',
            content_style: `body { font-family:Helvetica,Arial,sans-serif; font-size:16px } 
            .mergetag {
              background: #e0f0ff;
              border: 1px solid #99c2ff;
              border-radius: 4px;
              padding: 1px 6px;
              color: #0052cc;
              font-size: 0.9em;
              cursor: default;
            }`
        }

        if (mergeTags) {
            config.plugins.push('custom_mergetags');
        }

        tinymce.init(config);

        function tinymce_uploadFileAsync(blob) {
            let headers = {};
            headers[abp.security.antiForgery.tokenHeaderName] = abp.security.antiForgery.getToken();

            return new Promise((resolve, reject) => {
                var UPPY_OPTIONS = {
                    endpoint: "/api/attachment-module/fine/upload",
                    formData: true,
                    fieldName: "qqfile",
                    method: "post",
                    headers: headers
                };

                var UPPY = new Uppy.Uppy().use(Uppy.XHRUpload, UPPY_OPTIONS);

                UPPY.cancelAll();

                UPPY.addFile({
                    id: "content-file",
                    name: blob.name,
                    type: blob.type,
                    data: blob,
                    meta: {
                        qqfilename: blob.name,
                        ownerId: ownerId,
                        attachmentOwner: attachmentOwner
                    },
                });

                UPPY.upload().then((result) => {
                    //console.log(result)
                    if (result.failed.length > 0) {
                        abp.message.error("File upload failed");
                        reject(result.failed);
                    } else {
                        var mediaDto = result.successful[0].response.body;

                        if (!mediaDto.success) {
                            //abp.message.error(mediaDto.message);
                            reject({ error: mediaDto.message });
                        } else {
                            resolve({ fileUrl: window.location.origin + mediaDto.filePath, mediaName: mediaDto.fileName });
                        }
                    }
                });
            });
        }
        function tinymce_uploadFile(blob, callback) {
            tinymce_uploadFileAsync(blob)
                .then(success => {
                    callback(success.fileUrl, success.mediaName);
                })
                .catch(faild => {
                    console.log(faild)
                    abp.message.error(faild.error);
                });
        }
    }
}
