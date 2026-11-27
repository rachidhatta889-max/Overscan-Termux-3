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
* { box-sizing:border-box; }

body {
    margin:0;
    padding:36px 54px;
    background:#090e19;
    color:#f1f5ff;
    font-family:'Samsung One',Arial,sans-serif;
    -webkit-font-smoothing:antialiased;
}

.header {
    display:flex;
    align-items:center;
    justify-content:space-between;
    margin-bottom:34px;
}

.brand {
    font-size:34px;
    font-weight:700;
    letter-spacing:-1px;
}

.brand span { color:#4894ff; }

.tag {
    padding:9px 17px;
    border:1px solid #283a58;
    border-radius:20px;
    color:#91a7c9;
    font-size:13px;
    letter-spacing:1.5px;
}

.hero {
    padding:35px 38px;
    margin-bottom:34px;
    border:1px solid #263b60;
    border-radius:20px;
    background:linear-gradient(110deg,#14294b,#101a30 65%,#17233a);
}

.hero h1 {
    margin:0 0 10px;
    font-size:36px;
}

.hero p {
    margin:0 0 23px;
    color:#a8b8d2;
    font-size:19px;
}

.search-form {
    display:flex;
    gap:12px;
    max-width:750px;
}

.search-input {
    flex:1;
    min-width:0;
    padding:14px 18px;
    border:2px solid #344967;
    border-radius:10px;
    background:#0b1527;
    color:white;
    font-size:18px;
}

.search-button {
    padding:14px 25px;
    border:2px solid #347fe8;
    border-radius:10px;
    background:#347fe8;
    color:white;
    font-size:18px;
    font-weight:600;
    cursor:pointer;
}

.section-head {
    display:flex;
    align-items:center;
    justify-content:space-between;
    margin:28px 0 15px;
}

h2 {
    margin:0;
    font-size:21px;
}

.items {
    display:grid;
    grid-template-columns:repeat(4,minmax(0,1fr));
    gap:16px;
}

.item {
    min-height:105px;
    padding:20px;
    background:#111c2e;
    border:2px solid #263750;
    border-radius:13px;
    color:#eaf2ff;
    text-decoration:none;
    display:flex;
    flex-direction:column;
    justify-content:center;
    overflow:hidden;
}

.item strong {
    font-size:18px;
    margin-bottom:8px;
    overflow:hidden;
    text-overflow:ellipsis;
    white-space:nowrap;
}

.item small {
    color:#91a7c9;
    font-size:13px;
    overflow:hidden;
    text-overflow:ellipsis;
    white-space:nowrap;
}

.empty {
    color:#8294b1;
    padding:18px 0;
    font-size:15px;
}

.footer {
    margin-top:35px;
    padding-top:18px;
    border-top:1px solid #263750;
    color:#71839f;
    font-size:13px;
}

a:focus,button:focus,input:focus {
    outline:3px solid #65a5ff;
    outline-offset:4px;
    background-color:#1b3150;
}

@media(max-width:900px) {
    body { padding:25px; }
    .items { grid-template-columns:repeat(2,minmax(0,1fr)); }
}
</style>
</head>
<body>

<div class='header'>
    <div class='brand'>OVER<span>SCAN</span></div>
    <div class='tag'>SMART TV BROWSER</div>
</div>

<div class='hero'>
    <h1>Your web, your screen</h1>
    <p>Discover the web on your big screen.</p>
    <form class='search-form' id='searchForm'>
        <input class='search-input' id='query'
            type='text' placeholder='Search or enter a website'
            autocomplete='off'>
        <button class='search-button' type='submit'>
            Search
        </button>
    </form>
</div>

<div class='section-head'>
    <h2>My favourites</h2>
</div>
<div class='items' id='favourites'>");

            AppendBookmarks(html, favourites, "No favourites saved yet");

            html.Append(@"</div>

<div class='section-head'>
    <h2>Recently visited</h2>
</div>
<div class='items' id='history'>");

            AppendBookmarks(html, history, "No recent pages");

            html.Append(@"</div>

<div class='footer'>
    OVERSCAN · Your web, your screen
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
                var columns = window.innerWidth <= 900 ? 2 : 4;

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
