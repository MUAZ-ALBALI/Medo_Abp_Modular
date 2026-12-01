/* ============================================================
Firebase Messaging Service Worker
============================================================ */
importScripts('https://www.gstatic.com/firebasejs/12.18.0/firebase-app-compat.js');
importScripts('https://www.gstatic.com/firebasejs/12.18.0/firebase-messaging-compat.js');

fetch(location.origin + '/api/app/firebase-settings/config')
    .then((resp) => resp.json())
    .then((firebaseConfig) => {
        firebase.initializeApp(firebaseConfig);
        var messaging = firebase.messaging();

        messaging.onBackgroundMessage((payload) => {

            console.log(
                '[firebase-messaging-sw.js] Background message:',
                payload
            );


            const title =
                payload?.data?.title ||
                payload?.notification?.title ||
                'Notification';


            const body =
                payload?.data?.body ||
                payload?.notification?.body ||
                '';


            const notificationOptions = {

                body: body,

                icon: '/favicon.ico',

                data: payload?.data || {}

            };

            self.registration.showNotification(
                title,
                notificationOptions
            );
        });
    })




/* ============================================================
   Notification click
   ============================================================ */

self.addEventListener(
    'notificationclick',
    (event) => {

        event.notification.close();


        const url =
            event.notification?.data?.url ||
            '/';


        event.waitUntil(

            clients.matchAll({
                type: 'window',
                includeUncontrolled: true
            })
                .then((clientList) => {

                    // Try to focus an existing tab
                    for (const client of clientList) {

                        if (
                            client.url === url &&
                            'focus' in client
                        ) {

                            return client.focus();
                        }
                    }


                    // Otherwise open a new tab
                    if (clients.openWindow) {

                        return clients.openWindow(url);
                    }

                })
        );
    }
);