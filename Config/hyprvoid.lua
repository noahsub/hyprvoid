---@module 'hl'

-- hyprvoid.conf
-- Keybinds and window rule for integration with Hyprland

--#######################################################################################################################
-- KEYBINDS
--#######################################################################################################################

-- Set main mod
local local_var_mainMod = "SUPER"

-- Open Hyprvoid selection UI to restore windows that have been minimized
hl.bind("ALT + TAB", hl.dsp.exec_cmd("hyprvoid"))

-- Minimize the currently focused window
hl.bind(local_var_mainMod .. " + " .. "B", hl.dsp.exec_cmd("hyprvoid --minimize"))

--#######################################################################################################################
-- WINDOW RULE
--#######################################################################################################################

hl.window_rule({
    name  = "hyprvoid-window",
    match = {
        class = "^(hyprvoid)$",
    },
    float = true,
    center = true,
    pin = true,
    stay_focused = true,
    dim_around = true,
    focus_on_activate = true,
})