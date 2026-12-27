using Newtonsoft.Json;

namespace DigitalBattleMap.UIElements;

/// <summary>
/// Hides everything on the 5e.tools bestiary page except the statblock, its hover windows and the dice roller.
/// </summary>
public static class StatblockFilter
{
    // The site uses !important inside CSS layers. Only a layer that is declared earlier can override that, so the style is added before the page loads.
    private const string Css = """
        @layer statblock-filter {
            body:has(#wrp-pagecontent) > :not(.viewport-wrapper, .ve-hwin, .rollbox),
            .viewport-wrapper:has(#wrp-pagecontent) > :not(:has(#wrp-pagecontent)),
            .viewport-wrapper :has(#wrp-pagecontent) > :not(#wrp-pagecontent, :has(#wrp-pagecontent)) {
                display: none !important;
            }

            .viewport-wrapper:has(#wrp-pagecontent),
            .viewport-wrapper :has(#wrp-pagecontent) {
                display: block !important;
                position: static !important;
                width: 100% !important;
                max-width: none !important;
                height: auto !important;
                max-height: none !important;
                margin: 0 !important;
                padding: 0 !important;
                overflow: visible !important;
            }

            #wrp-pagecontent {
                max-height: none !important;
                margin: 0 !important;
                padding: 8px !important;
                overflow: visible !important;
            }
        }
        """;

    public static readonly string Script = $$"""
        (() => {
            if (location.hostname !== '5e.tools' || location.pathname !== '/bestiary.html') {
                return;
            }

            const addStyle = () => {
                const style = document.createElement('style');
                style.textContent = {{JsonConvert.SerializeObject(Css)}};
                document.documentElement.prepend(style);
            };

            if (document.documentElement) {
                addStyle();
                return;
            }

            new MutationObserver((_, observer) => {
                if (document.documentElement) {
                    observer.disconnect();
                    addStyle();
                }
            }).observe(document, { childList: true });
        })();
        """;
}
