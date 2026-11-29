# Super Clone (Windows)

Halka phulka Windows app cloner, native C# (.NET 8) + WebView2 se bana hua. Koi Tauri nahi, koi HTML/JS nahi, koi ads nahi, koi limit nahi, koi paywall nahi.

## Download (installer ki zaroorat nahi, Rust install kiye baghair)

Seedha Releases page se:

https://github.com/Jaani2634/super-clone-windows/releases/latest

Wahan se `SuperClone.exe` download karein aur double click karke chalyein. Install karne ki zaroorat nahi, single file hai. .NET alag se install karne ki zaroorat nahi, exe me sab kuch hai.

## Pehla clone kaise jodein

1. App kholein.
2. Clone ka naam likhein, jaise "Muse 1".
3. Preset se site chunein (Muse, Telegram Web, WhatsApp Web, Facebook, Instagram, Gmail, YouTube, X, TikTok) ya Custom par apna URL likhein.
4. "Clone jodein" dabayein.
5. List me us clone ke samne "Kholein" dabayein, us ki window khul jayegi.
6. Us window me apne us account se login karein, sirf pehli dafa.
7. Window band kar dein. Login usi clone ki profile me save rehta hai, dobara kholne par login nahi manga jayega.
8. Doosra account jodne ke liye wahi steps dohrayein. Pehla clone logout nahi hoga, kyunke har clone ki profile alag hai.

## Features

- Unlimited clones, koi limit nahi.
- Har clone ki apni alag WebView2 profile, cookies aur login alag rehte hain.
- Kholein, naam badlein, cache saaf karein, hatayein.
- Cache saaf karne se us clone se logout ho jayega aur dobara login karna parega.
- Profiles yahan save hote hain: Windows me `%APPDATA%\SuperClone\profiles\`

## Kya is me nahi hai

- Koi password save nahi hota.
- Koi ads nahi, koi paywall nahi, koi account limit nahi.
- Ye app kisi site ka login bypass nahi karti. Login hamesha us site ki apni window me hota hai.

## Masla aaye to

- "WebView2 Runtime nahi mila" aaye to Microsoft Edge WebView2 Runtime install karein: https://developer.microsoft.com/en-us/microsoft-edge/webview2/
- Windows 10 ya 11 par WebView2 pehle se hota hai.

## English summary

Lightweight native Windows app cloner built with C# (.NET 8 WinForms) + WebView2. No Tauri, no HTML/JS, no ads, no limits, no paywall. Add a clone by name + URL (or a one-tap preset), open it, log in once inside its own window, and the session persists in that clone's isolated profile folder. No passwords are stored. Single-file exe, no install needed, no separate .NET install needed.
