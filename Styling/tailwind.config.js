// =====================================================================
// tailwind.config.js
// ---------------------------------------------------------------------
// Our own colour and font names, used in class="..." everywhere
// (bg-cream, text-ink, border-sand, font-display ...).
//
// The web version loaded Tailwind from the internet. The desktop app
// must work WITHOUT internet, so the styles are built ONCE into a normal
// CSS file:  wwwroot/css/app.css
//
// You only need to rebuild it if you add NEW Tailwind classes to a
// .razor or .cs file. Run this inside the Styling folder (needs Node.js):
//
//     npx tailwindcss@3 -c tailwind.config.js -i input.css -o ../wwwroot/css/app.css --minify
// =====================================================================

module.exports = {
    // The files Tailwind reads to find which classes we use
    content: ["../**/*.razor", "../**/*.cs", "../wwwroot/index.html"],

    theme: {
        extend: {
            colors: {
                cream:   '#0B1524',   // page background
                paper:   '#132238',   // card background
                sand:    '#2A3F5F',   // borders
                olive:   '#FFB000',   // buttons and accents
                oliveDk: '#E09A00',   // button hover colour
                ink:     '#EAF0F8',   // main text
                muted:   '#8FA3BF',   // small grey text
            },
            fontFamily: {
                display: ['Bahnschrift', '"DIN Alternate"', 'Inter', 'sans-serif'],
                body: ['Inter', 'ui-sans-serif', 'system-ui', 'sans-serif'],
            },
        }
    }
};
