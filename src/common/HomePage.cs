using System;
using System.Collections.Generic;
using System.Text;

namespace Overscan
{
    internal static class HomePage
    {
        public const string BaseUrl = "https://overscan.start/";

        public static string Build(
            IList<Bookmark> favourites,
            IList<Bookmark> history,
            string searchUrl)
        {
            var html = new StringBuilder();

            html.Append(@"<!doctype html>
<html>
<head>
<meta charset='utf-8'>
<meta name='viewport' content='width=device-width, initial-scale=1'>
<title>Overscan</title>

<style>
* {
    box-sizing:border-box;
}

html, body {
    margin:0;
    min-height:100%;
    background:#080b13;
    color:#f4f6fc;
    font-family:Arial,sans-serif;
    -webkit-font-smoothing:antialiased;
}

body {
    background:
        radial-gradient(ellipse at 75% 10%,#17233d 0%,transparent 48%),
        linear-gradient(135deg,#080b13,#0d1220 65%,#090d17);
}

.app-shell {
    display:flex;
    min-height:100vh;
}

.sidebar {
    width:235px;
    min-width:235px;
    padding:35px 22px;
    background:rgba(7,10,18,.94);
    border-right:1px solid #20283a;
    display:flex;
    flex-direction:column;
}

.brand {
    font-size:29px;
    font-weight:900;
    letter-spacing:-1.5px;
    margin:5px 0 9px 8px;
}

.brand span {
    color:#ef354c;
}

.brand-sub {
    color:#69758d;
    font-size:10px;
    letter-spacing:3px;
    margin-left:9px;
    margin-bottom:65px;
}

.nav-title {
    color:#58647b;
    font-size:10px;
    font-weight:bold;
    letter-spacing:2px;
    margin:0 0 17px 12px;
}

.nav-link {
    display:block;
    padding:16px 14px;
    margin-bottom:9px;
    border-radius:10px;
    text-decoration:none;
    color:#9ba9c1;
    font-size:15px;
    font-weight:bold;
    border:1px solid transparent;
}

.nav-link.active {
    color:white;
    background:linear-gradient(100deg,#3a1725,#191725);
    border-left:3px solid #f04458;
}

.nav-link:focus {
    outline:3px solid #f04458;
    background:#302033;
    color:white;
}

.sidebar-bottom {
    margin-top:auto;
    padding:17px 10px;
    border-top:1px solid #20283a;
    color:#63718a;
    font-size:11px;
    line-height:1.8;
    letter-spacing:1px;
}

.main {
    flex:1;
    min-width:0;
    padding:38px 48px 28px;
}

.topbar {
    display:flex;
    align-items:center;
    justify-content:space-between;
    margin-bottom:38px;
}

.page-label {
    color:#7f8da7;
    font-size:12px;
    letter-spacing:2px;
    font-weight:bold;
}

.status {
    color:#9caac0;
    font-size:11px;
    letter-spacing:1.5px;
    padding:10px 17px;
    border:1px solid #29344b;
    border-radius:30px;
    background:#101827;
}

.hero {
    position:relative;
    overflow:hidden;
    padding:43px 42px;
    min-height:235px;
    margin-bottom:35px;
    border:1px solid #30334a;
    border-radius:17px;
    background:
        radial-gradient(ellipse at 90% 20%,rgba(224,48,73,.19),transparent 43%),
        linear-gradient(110deg,#1a2034,#121a2c 65%,#211b30);
}

.hero:after {
    content:'';
    position:absolute;
    width:240px;
    height:240px;
    right:45px;
    top:-110px;
    border:1px solid rgba(239,65,87,.16);
    border-radius:50%;
    box-shadow:0 0 0 35px rgba(239,65,87,.025),
               0 0 0 70px rgba(239,65,87,.02);
    pointer-events:none;
}

.hero-kicker {
    color:#f05a70;
    font-size:11px;
    letter-spacing:3px;
    font-weight:bold;
    margin-bottom:13px;
}

.hero h1 {
    font-size:39px;
    margin:0 0 10px;
    letter-spacing:-1px;
}

.hero p {
    color:#a3aec2;
    font-size:16px;
    margin:0 0 25px;
}

.search-form {
    display:flex;
    gap:10px;
    max-width:760px;
    position:relative;
    z-index:2;
}

.search-input {
    flex:1;
    min-width:0;
    height:53px;
    padding:0 19px;
    border:1px solid #39465e;
    border-radius:9px;
    background:#0b1221;
    color:white;
    font-size:17px;
}

.search-input:focus {
    outline:2px solid #ef4058;
    border-color:#ef4058;
    background:#151b2c;
}

.search-button {
    min-width:125px;
    padding:0 22px;
    border:1px solid #f04459;
    border-radius:9px;
    background:linear-gradient(135deg,#ee4058,#bd243f);
    color:white;
    font-size:16px;
    font-weight:bold;
    cursor:pointer;
}

.search-button:focus {
    outline:3px solid #ff8b99;
    outline-offset:4px;
}

.section-head {
    display:flex;
    align-items:center;
    justify-content:space-between;
    margin:32px 0 17px;
}

.section-title {
    display:flex;
    align-items:center;
    gap:12px;
}

.section-mark {
    width:4px;
    height:23px;
    border-radius:5px;
    background:#ed4058;
}

.section-head h2 {
    font-size:20px;
    margin:0;
    letter-spacing:-.3px;
}

.section-note {
    color:#66758e;
    font-size:11px;
    letter-spacing:1px;
}

.items {
    display:grid;
    grid-template-columns:repeat(3,minmax(0,1fr));
    gap:15px;
}

.item {
    min-height:112px;
    padding:20px;
    display:flex;
    flex-direction:column;
    justify-content:center;
    text-decoration:none;
    overflow:hidden;
    border:1px solid #29354b;
    border-radius:12px;
    background:linear-gradient(145deg,#151f32,#101725);
    color:#edf2fc;
    position:relative;
}

.item:before {
    content:'';
    position:absolute;
    left:0;
    top:0;
    bottom:0;
    width:3px;
    background:#34445f;
}

.item strong {
    font-size:16px;
    margin-bottom:10px;
    overflow:hidden;
    text-overflow:ellipsis;
    white-space:nowrap;
}

.item small {
    color:#8798b3;
    font-size:12px;
    overflow:hidden;
    text-overflow:ellipsis;
    white-space:nowrap;
}

.item:focus {
    outline:3px solid #ef4058;
    outline-offset:2px;
    background:linear-gradient(145deg,#38202f,#1e1c2c);
    border-color:#ef4058;
    box-shadow:0 0 22px rgba(239,64,88,.25);
}

.empty {
    grid-column:1/-1;
    padding:25px;
    color:#74839c;
    border:1px dashed #344057;
    border-radius:12px;
    background:rgba(18,27,43,.55);
    font-size:14px;
}

.footer {
    margin-top:45px;
    padding-top:18px;
    border-top:1px solid #202a3d;
    color:#65728a;
    font-size:11px;
    letter-spacing:2px;
    display:flex;
    justify-content:space-between;
}

a:focus {
    outline-offset:3px;
}

@media(max-width:1100px) {
    .sidebar {
        width:185px;
        min-width:185px;
        padding:25px 14px;
    }

    .main {
        padding:28px 25px;
    }

    .items {
        grid-template-columns:repeat(2,minmax(0,1fr));
    }

    .hero h1 {
        font-size:32px;
    }
}
</style>
</head>

<body>
<div class='app-shell'>

<aside class='sidebar'>

    <div class='brand'>OVER<span>SCAN</span></div>
    <div class='brand-sub'>SMART TV BROWSER</div>

    <div class='nav-title'>WORKSPACE</div>

    <a class='nav-link active' href='#home'>HOME</a>
    <a class='nav-link' href='#favourites-section'>FAVOURITES</a>
    <a class='nav-link' href='#history-section'>HISTORY</a>

    <div class='sidebar-bottom'>
        YOUR WEB<br>
        YOUR SCREEN<br>
        <span style='color:#ed4058'>●</span> OVERSCAN
    </div>

</aside>

<main class='main' id='home'>

    <div class='topbar'>
        <div class='page-label'>YOUR PERSONAL WEB SPACE</div>
        <div class='status'>SMART TV EXPERIENCE</div>
    </div>

    <section class='hero'>

        <div class='hero-kicker'>WELCOME TO OVERSCAN</div>

        <h1>Your web, your screen.</h1>

        <p>Discover the web on your big screen.</p>

        <form class='search-form' id='searchForm'>

            <input
                class='search-input'
                id='query'
                type='text'
                placeholder='Search or enter a website'
                autocomplete='off'>

            <button class='search-button' type='submit'>
                Search
            </button>

        </form>

    </section>

    <section id='favourites-section'>

        <div class='section-head'>
            <div class='section-title'>
                <div class='section-mark'></div>
                <h2>My favourites</h2>
            </div>
            <div class='section-note'>YOUR SAVED WEBSITES</div>
        </div>

        <div class='items' id='favourites'>");

            AppendBookmarks(html, favourites, "No favourites saved yet");

            html.Append(@"</div>
    </section>

    <section id='history-section'>

        <div class='section-head'>
            <div class='section-title'>
                <div class='section-mark'></div>
                <h2>Recently visited</h2>
            </div>
            <div class='section-note'>YOUR RECENT ACTIVITY</div>
        </div>

        <div class='items' id='history'>");

            AppendBookmarks(html, history, "No recent pages");

            html.Append(@"</div>
    </section>

    <footer class='footer'>
        <span>OVERSCAN · YOUR WEB, YOUR SCREEN</span>
        <span>SMART TV BROWSER</span>
    </footer>

</main>
</div>

<script>
(function() {

    var input = document.getElementById('query');
    var form = document.getElementById('searchForm');

    form.addEventListener('submit', function(e) {

        e.preventDefault();

        var value = input.value.trim();

        if (!value) return;

        var target;

        if (/^https?:\/\//i.test(value)) {
            target = value;
        } else if (/^[a-z0-9-]+\.[a-z]{2,}/i.test(value)) {
            target = 'https://' + value;
        } else {
            target = 'https://www.google.com/search?q=' +
                     encodeURIComponent(value);
        }

        window.location.href = target;
    });

    function setupGrid(container) {

        var items = Array.prototype.slice.call(
            container.querySelectorAll('a')
        );

        items.forEach(function(item, index) {

            item.addEventListener('keydown', function(e) {

                var next = -1;
                var columns = window.innerWidth <= 1100 ? 2 : 3;

                if (e.key === 'ArrowRight') next = index + 1;
                else if (e.key === 'ArrowLeft') next = index - 1;
                else if (e.key === 'ArrowDown') next = index + columns;
                else if (e.key === 'ArrowUp') next = index - columns;
                else return;

                if (next >= 0 && next < items.length) {
                    e.preventDefault();
                    items[next].focus();
                }
            });
        });
    }

    setupGrid(document.getElementById('favourites'));
    setupGrid(document.getElementById('history'));

    document.addEventListener('keydown', function(e) {
        if (e.key === 'Escape') {
            input.blur();
        }
    });

})();
</script>

</body>
</html>");

            return html.ToString();
        }

        private static void AppendBookmarks(
            StringBuilder html,
            IList<Bookmark> bookmarks,
            string emptyMessage)
        {
            if (bookmarks == null || bookmarks.Count == 0)
            {
                html.Append("<div class='empty'>");
                html.Append(Encode(emptyMessage));
                html.Append("</div>");
                return;
            }

            foreach (Bookmark bookmark in bookmarks)
            {
                if (bookmark == null)
                    continue;

                string url = bookmark.Url ?? "";
                string title = bookmark.Title ?? url;

                if (string.IsNullOrWhiteSpace(url))
                    continue;

                html.Append("<a class='item' href='");
                html.Append(Encode(url));
                html.Append("'><strong>");
                html.Append(Encode(title));
                html.Append("</strong><small>");
                html.Append(Encode(url));
                html.Append("</small></a>");
            }
        }

        private static string Encode(string value)
        {
            if (value == null)
                return "";

            return value
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&#39;");
        }
    }
}
