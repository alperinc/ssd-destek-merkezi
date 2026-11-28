// Orion Servis Portalı - service worker (Faz 2: Web Push)
self.addEventListener('install', function (e) {
    self.skipWaiting();
});
self.addEventListener('activate', function (e) {
    e.waitUntil(self.clients.claim());
});

// Push bildirimi geldiğinde
self.addEventListener('push', function (e) {
    var data = {};
    try { data = e.data ? e.data.json() : {}; }
    catch (_) { data = { title: 'Orion Servis', body: e.data ? e.data.text() : '' }; }

    var title = data.title || 'Orion Servis';
    var options = {
        body: data.body || '',
        icon: '/images/orion_ssd.svg',
        badge: '/images/orion_ssd.svg',
        vibrate: [120, 60, 120],
        tag: 'orion-servis-is',
        renotify: true,
        data: { url: data.url || '/Servis/Index' }
    };
    e.waitUntil(self.registration.showNotification(title, options));
});

// Bildirime tıklanınca: açık sekme varsa odakla, yoksa aç
self.addEventListener('notificationclick', function (e) {
    e.notification.close();
    var hedef = (e.notification.data && e.notification.data.url) || '/Servis/Index';
    e.waitUntil(
        self.clients.matchAll({ type: 'window', includeUncontrolled: true }).then(function (list) {
            for (var i = 0; i < list.length; i++) {
                var c = list[i];
                if ('focus' in c) {
                    if ('navigate' in c) { try { c.navigate(hedef); } catch (_) { } }
                    return c.focus();
                }
            }
            if (self.clients.openWindow) return self.clients.openWindow(hedef);
        })
    );
});
