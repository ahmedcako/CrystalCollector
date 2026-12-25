# WebGL hosting

The published game is available at https://ahmedcako.github.io/cg-unity-cako-bekjiri/.
The deployment workflow completed successfully and the start screen was tested in a separate browser.

The repository contains WebGL/CrystalCollector-WebGL.zip and .github/workflows/pages.yml.
GitHub Pages uses GitHub Actions as its source. The workflow extracts the build and deploys
index.html, Build/, TemplateData/ and .nojekyll to Pages.

To update the site, replace the WebGL ZIP with a newly tested build and push to main.
The workflow runs automatically when the ZIP changes. It can also be run manually from Actions.
Check the deployment result and open the live URL after each update.

For local testing, extract the WebGL ZIP and serve its contents using a local HTTP server.
For example, run python -m http.server 8765 from the extracted directory, then open http://127.0.0.1:8765/. Press Ctrl+C to stop the server.


