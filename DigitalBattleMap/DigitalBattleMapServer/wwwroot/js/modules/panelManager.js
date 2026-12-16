const PanelManager = (() => {
    const getPanel = () => document.getElementById("conditionInfoPanel");

    const setButtonActiveState = (isActive) => {
        const btn = document.getElementById("btnOpenConditionInfo");
        btn.classList.toggle("active", isActive);
    };

    const isOpen = () => getPanel().classList.contains("is-open");

    const showConditionPanel = () => {
        getPanel().classList.add("is-open");
        setButtonActiveState(true);
    };

    const hideConditionPanel = () => {
        getPanel().classList.remove("is-open");
        setButtonActiveState(false);
    };

    const initializeEventListeners = () => {
        document.getElementById("closeConditionInfo").addEventListener("click", () => {
            hideConditionPanel();
        });

        document.getElementById("btnOpenConditionInfo").addEventListener("click", () => {
            if (!isOpen()) {
                ConditionManager.reloadActiveConditions();
                showConditionPanel();
            } else {
                hideConditionPanel();
            }
        });
    };

    return {
        showConditionPanel,
        hideConditionPanel,
        initializeEventListeners
    };
})();
