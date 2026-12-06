package io.github.thebusybiscuit.slimefun4.utils;

import org.bukkit.Material;
import org.bukkit.inventory.ItemStack;
import org.bukkit.inventory.meta.ItemMeta;
import org.junit.jupiter.api.AfterAll;
import org.junit.jupiter.api.Assertions;
import org.junit.jupiter.api.BeforeAll;
import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.api.Test;

import be.seeseemelk.mockbukkit.MockBukkit;

class TestItemNames {

    @BeforeAll
    public static void load() {
        MockBukkit.mock();
    }

    @AfterAll
    public static void unload() {
        MockBukkit.unmock();
    }

    @Test
    @DisplayName("Item names never come out as dough's 'unknown' (Minecraft 26.x)")
    void testItemNames() {
        Assertions.assertEquals("null", SlimefunUtils.getItemName(null));

        String vanilla = SlimefunUtils.getItemName(new ItemStack(Material.DIAMOND_SWORD));
        Assertions.assertNotEquals("unknown", vanilla);
        Assertions.assertTrue(vanilla.toLowerCase().contains("diamond"), vanilla);

        ItemStack named = new ItemStack(Material.DIAMOND);
        ItemMeta meta = named.getItemMeta();
        meta.setDisplayName("Shiny");
        named.setItemMeta(meta);
        Assertions.assertEquals("Shiny", SlimefunUtils.getItemName(named));
    }
}
