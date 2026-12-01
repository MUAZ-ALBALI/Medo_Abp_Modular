(function ($) {
    var l = abp.localization.getResource("NotificationModule");
    let dir = abp.localization.currentCulture.isRightToLeft ? "rtl" : "ltr";

    notificationModule.notifications.notification.getUnReadCount().then(function (response) {
        if (response > 0) {
            $('.notification-badge').html(response).show();
        }
        else {
            $('.notification-badge').html(response).hide();
        }
    });

    $(".page-header-notifications-dropdown").on("click", () => {
        $(".lpx-mobile-menu .page-header-notifications-li .lpx-context-menu").css('width','stretch').toggleClass('show');

        notificationModule.notifications.notification.getList({ maxResultCount: 100 }).then(function (response) {
            let li = '';
            if (response.items.length) {
                $.each(response.items, function (index, x) {
                    let link = 'javascript:void(0)';
                    let properties_Html = '';
                    let properties = Object.entries(x.properties ?? {});
                    if (properties.length > 0) {
                        for (let i = 0; i < properties.length; i += 2) {
                            properties_Html += `<div class="d-flex justify-content-between m-1" style="direction: ${dir}">`;
                            properties_Html += `<div class="d-flex">
                                                    <bdi class="fw-medium text-muted">${properties[i][0] ?? ""}:</bdi>
                                                    <bdi class="fw-medium ">${properties[i][1] ?? ""}</bdi>
                                                </div>`;
                            if (properties[i + 1]) {
                                properties_Html += `<div class="d-flex">
                                                        <bdi class="fw-medium text-muted">${properties[i + 1][0] ?? ""}:</bdi>
                                                        <bdi class="fw-medium ">${properties[i + 1][1] ?? ""}</bdi>
                                                    </div>`;
                            }
                            properties_Html += `</div>`;
                        }
                    }

                    switch (x.notificationType) {
                        case 'Information':
                            //link = `/****/${x.entityId}`;
                            break;
                        case 'AttachmentProcessFiles':
                            link = `/SettingManagement#${x.entityId}`;
                            break;

                        default:
                    }

                    li += `<li class="outer-menu-item border-bottom">
                                <div class="lpx-menu-item-title">
                                    ${luxon.DateTime.fromISO(x.creationTime, { locale: abp.localization.currentCulture.name })
                                        .toLocaleString({ year: 'numeric', month: 'short', day: 'numeric', hour: 'numeric', minute: 'numeric' })
                                    }
                                </div>

                                <ul class="lpx-notification-items lpx-inner-menu">
                                    <li class="lpx-notification-item ${x.isRead ? '' : 'unread'}">
                                        <a class="lpx-notification-item-link" href="${link}" data-bs-toggle="tooltip" data-bs-placement="top" title="">
                                            <div>
                                                <p class="lpx-notification-text">
                                                    <span class="lpx-notification-text-highlight">${x.title}</span> 
                                                </p>
                                                <p class="lpx-notification-text">
                                                    ${x.body ?? ''}
                                                </p>
                                                <p class="lpx-notification-text">
                                                    ${properties_Html}
                                                </p>
                                            </div>
                                        </a>
                                    </li>
                                </ul>
                            </li>`
                });
            } else {
                li += `<li>
                        <a class="text-dark d-flex py-2" href="javascript:void(0)">
                            <div class="flex-grow-1 ps-2">
                                <div class="fw-semibold">${l('There Is No Notification')}</div>
                            </div>
                        </a>
                    </li>`
            }

            $('.notifications-list').css('width', '30rem').empty().append(li);

            notificationModule.notifications.notification.postMarkAllAsRead().then(function () {
                $('.notification-badge').html('').hide();
            });
        });
    });
})(jQuery);