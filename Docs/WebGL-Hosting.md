# WebGL hosting

The WebGL build was tested in a local browser through the exit screen. For static hosting, use the contents of Builds/WebGL-Hosting after running Source/prepare_webgl.ps1. The separately supplied WebGL package already contains these files.

The repository also includes WebGL/CrystalCollector-WebGL.zip and .github/workflows/pages.yml. Select GitHub Actions under Settings > Pages, then run the Publish Crystal Collector WebGL workflow from Actions. The deployment environment displays the resulting URL.

For GitHub Pages, put index.html, Build/, TemplateData/ and .nojekyll at the root of the Pages publishing directory. Enable Pages in the repository settings and open the published address to verify it. A public address has not been created.

To test locally, run Start-WebGL.ps1 from the supplied WebGL package. It serves the game at http://127.0.0.1:8765/. Press Ctrl+C to stop it.
