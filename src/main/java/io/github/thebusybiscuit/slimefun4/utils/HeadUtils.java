package io.github.thebusybiscuit.slimefun4.utils;

import java.net.MalformedURLException;
import java.net.URI;
import java.net.URL;
import java.nio.charset.StandardCharsets;
import java.util.Base64;
import java.util.UUID;

import javax.annotation.Nonnull;
import javax.annotation.ParametersAreNonnullByDefault;

import org.apache.commons.lang.Validate;
import org.bukkit.Bukkit;
import org.bukkit.Material;
import org.bukkit.block.Block;
import org.bukkit.block.BlockState;
import org.bukkit.block.Skull;
import org.bukkit.inventory.ItemStack;
import org.bukkit.inventory.meta.SkullMeta;
import org.bukkit.profile.PlayerProfile;
import org.bukkit.profile.PlayerTextures;

import com.google.gson.JsonParser;

/**
 * Builds custom player heads with the public Bukkit profile API.
 * <p>
 * Replaces dough's {@code PlayerSkin}/{@code PlayerHead}, whose {@code CustomGameProfile}
 * extends Mojang's {@code GameProfile}, which became {@code final} in Minecraft 26.x.
 * <p>
 * The profiles are built exactly like dough built them (same name, same UUID derived from
 * the texture, same skin URL), so heads made before and after this change still stack.
 */
public final class HeadUtils {

    /** The profile name dough used. Keep it, or old and new heads won't stack. */
    private static final String PROFILE_NAME = "CS-CoreLib";
    private static final String TEXTURE_URL = "http://textures.minecraft.net/texture/";

    private HeadUtils() {}

    /**
     * Profile from a base64 texture value, like {@code PlayerSkin.fromBase64(String)}.
     */
    public static @Nonnull PlayerProfile fromBase64(@Nonnull String base64) {
        Validate.notNull(base64, "The base64 texture cannot be null");

        UUID uuid = UUID.nameUUIDFromBytes(base64.getBytes(StandardCharsets.UTF_8));
        String json = new String(Base64.getDecoder().decode(base64), StandardCharsets.UTF_8);
        String url = JsonParser.parseString(json).getAsJsonObject().getAsJsonObject("textures").getAsJsonObject("SKIN").get("url").getAsString();

        return create(uuid, url);
    }

    /**
     * Profile from a texture hash, like {@code PlayerSkin.fromHashCode(String)}.
     */
    public static @Nonnull PlayerProfile fromHash(@Nonnull String hash) {
        Validate.notNull(hash, "The texture hash cannot be null");
        return fromHash(UUID.nameUUIDFromBytes(hash.getBytes(StandardCharsets.UTF_8)), hash);
    }

    /**
     * Profile from a texture hash with a fixed {@link UUID}, like {@code PlayerSkin.fromHashCode(UUID, String)}.
     */
    @ParametersAreNonnullByDefault
    public static @Nonnull PlayerProfile fromHash(UUID uuid, String hash) {
        Validate.notNull(uuid, "The uuid cannot be null");
        Validate.notNull(hash, "The texture hash cannot be null");
        return create(uuid, TEXTURE_URL + hash);
    }

    /**
     * The base64 texture value for a texture hash.
     */
    public static @Nonnull String hashToBase64(@Nonnull String hash) {
        String json = "{\"textures\":{\"SKIN\":{\"url\":\"" + TEXTURE_URL + hash + "\"}}}";
        return Base64.getEncoder().encodeToString(json.getBytes(StandardCharsets.UTF_8));
    }

    /**
     * A {@link Material#PLAYER_HEAD} with the given profile.
     */
    public static @Nonnull ItemStack getItemStack(@Nonnull PlayerProfile profile) {
        ItemStack item = new ItemStack(Material.PLAYER_HEAD);
        SkullMeta meta = (SkullMeta) item.getItemMeta();
        meta.setOwnerProfile(profile);
        item.setItemMeta(meta);
        return item;
    }

    /**
     * Applies the profile to a player head block. Must run on the block's region thread.
     *
     * @param sendBlockUpdate
     *            Whether to update neighbouring blocks (physics)
     */
    @ParametersAreNonnullByDefault
    public static void setSkin(Block block, PlayerProfile profile, boolean sendBlockUpdate) {
        BlockState state = block.getState();

        if (!(state instanceof Skull skull)) {
            throw new IllegalArgumentException("Cannot set a skin on " + block.getType() + ", it is not a player head");
        }

        skull.setOwnerProfile(profile);
        skull.update(true, sendBlockUpdate);
    }

    private static @Nonnull PlayerProfile create(@Nonnull UUID uuid, @Nonnull String url) {
        PlayerProfile profile = Bukkit.createPlayerProfile(uuid, PROFILE_NAME);
        PlayerTextures textures = profile.getTextures();

        try {
            textures.setSkin(toURL(url));
        } catch (MalformedURLException x) {
            throw new IllegalArgumentException("Invalid skin url: " + url, x);
        }

        profile.setTextures(textures);
        return profile;
    }

    private static @Nonnull URL toURL(@Nonnull String url) throws MalformedURLException {
        return URI.create(url).toURL();
    }
}
