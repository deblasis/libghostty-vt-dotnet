// Compatibility forwarders preserving the curated facade signatures.
// The native ABI is owned by Ghostty.Vt.Raw; this file has no P/Invokes.
using Ghostty.Vt.Raw;

namespace Ghostty.Vt.Native;

internal static unsafe class NativeMethods
{
    internal static int ghostty_terminal_new(nint allocator, nint* terminal, ushort cols, ushort rows)
    {
        return (int)GhosttyVtNative.ghostty_terminal_new((GhosttyAllocator*)allocator, terminal, cols, rows);
    }

    internal static void ghostty_terminal_free(nint terminal)
    {
        GhosttyVtNative.ghostty_terminal_free(terminal);
    }

    internal static void ghostty_terminal_reset(nint terminal)
    {
        GhosttyVtNative.ghostty_terminal_reset(terminal);
    }

    internal static int ghostty_terminal_resize(nint terminal, ushort cols, ushort rows, uint cell_width_px, uint cell_height_px)
    {
        return (int)GhosttyVtNative.ghostty_terminal_resize(terminal, cols, rows, cell_width_px, cell_height_px);
    }

    internal static void ghostty_terminal_vt_write(nint terminal, byte* data, nuint len)
    {
        GhosttyVtNative.ghostty_terminal_vt_write(terminal, data, len);
    }

    internal static int ghostty_terminal_get(nint terminal, int data, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_terminal_get(terminal, (GhosttyTerminalData)data, @out);
    }

    internal static int ghostty_terminal_get_multi(nint terminal, nuint count, int* keys, void** values, nuint* out_written)
    {
        return (int)GhosttyVtNative.ghostty_terminal_get_multi(terminal, count, (GhosttyTerminalData*)keys, values, out_written);
    }

    internal static int ghostty_terminal_set(nint terminal, int option, void* value)
    {
        return (int)GhosttyVtNative.ghostty_terminal_set(terminal, (GhosttyTerminalOption)option, value);
    }

    internal static int ghostty_terminal_grid_ref(nint terminal, GhosttyPointNative point, GhosttyGridRefNative* out_ref)
    {
        return (int)GhosttyVtNative.ghostty_terminal_grid_ref(terminal, *(GhosttyPoint*)&point, (GhosttyGridRef*)out_ref);
    }

    internal static int ghostty_terminal_point_from_grid_ref(nint terminal, GhosttyGridRefNative* grid_ref, int tag, GhosttyPointCoordinateNative* @out)
    {
        return (int)GhosttyVtNative.ghostty_terminal_point_from_grid_ref(terminal, (GhosttyGridRef*)grid_ref, (GhosttyPointTag)tag, (GhosttyPointCoordinate*)@out);
    }

    internal static int ghostty_terminal_scroll_viewport(nint terminal, GhosttyTerminalScrollViewportNative behavior)
    {
        return (int)GhosttyVtNative.ghostty_terminal_scroll_viewport(terminal, *(GhosttyTerminalScrollViewport*)&behavior);
    }

    internal static int ghostty_render_state_new(nint allocator, nint* state)
    {
        return (int)GhosttyVtNative.ghostty_render_state_new((GhosttyAllocator*)allocator, state);
    }

    internal static void ghostty_render_state_free(nint state)
    {
        GhosttyVtNative.ghostty_render_state_free(state);
    }

    internal static int ghostty_render_state_update(nint state, nint terminal)
    {
        return (int)GhosttyVtNative.ghostty_render_state_update(state, terminal);
    }

    internal static int ghostty_render_state_get(nint state, int data, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_render_state_get(state, (GhosttyRenderStateData)data, @out);
    }

    internal static int ghostty_render_state_row_iterator_new(nint allocator, nint* out_iterator)
    {
        return (int)GhosttyVtNative.ghostty_render_state_row_iterator_new((GhosttyAllocator*)allocator, out_iterator);
    }

    internal static void ghostty_render_state_row_iterator_free(nint iterator)
    {
        GhosttyVtNative.ghostty_render_state_row_iterator_free(iterator);
    }

    internal static bool ghostty_render_state_row_iterator_next(nint iterator)
    {
        return GhosttyVtNative.ghostty_render_state_row_iterator_next(iterator) != 0;
    }

    internal static int ghostty_render_state_row_get(nint iterator, int data, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_render_state_row_get(iterator, (GhosttyRenderStateRowData)data, @out);
    }

    internal static int ghostty_render_state_row_cells_new(nint allocator, nint* out_cells)
    {
        return (int)GhosttyVtNative.ghostty_render_state_row_cells_new((GhosttyAllocator*)allocator, out_cells);
    }

    internal static void ghostty_render_state_row_cells_free(nint cells)
    {
        GhosttyVtNative.ghostty_render_state_row_cells_free(cells);
    }

    internal static bool ghostty_render_state_row_cells_next(nint cells)
    {
        return GhosttyVtNative.ghostty_render_state_row_cells_next(cells) != 0;
    }

    internal static int ghostty_render_state_row_cells_select(nint cells, ushort x)
    {
        return (int)GhosttyVtNative.ghostty_render_state_row_cells_select(cells, x);
    }

    internal static int ghostty_render_state_row_cells_get(nint cells, int data, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_render_state_row_cells_get(cells, (GhosttyRenderStateRowCellsData)data, @out);
    }

    internal static int ghostty_row_get(ulong row, int data, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_row_get((nuint)row, (GhosttyRowData)data, @out);
    }

    internal static int ghostty_cell_get(ulong cell, int data, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_cell_get((nuint)cell, (GhosttyCellData)data, @out);
    }

    internal static int ghostty_render_state_get_multi(nint state, nuint count, int* keys, void** values, nuint* out_written)
    {
        return (int)GhosttyVtNative.ghostty_render_state_get_multi(state, count, (GhosttyRenderStateData*)keys, values, out_written);
    }

    internal static void ghostty_formatter_free(nint formatter)
    {
        GhosttyVtNative.ghostty_formatter_free(formatter);
    }

    internal static int ghostty_formatter_format_buf(nint formatter, byte* buf, nuint buf_len, nuint* out_written)
    {
        return (int)GhosttyVtNative.ghostty_formatter_format_buf(formatter, buf, buf_len, out_written);
    }

    internal static int ghostty_formatter_format_alloc(nint formatter, nint allocator, byte** out_ptr, nuint* out_len)
    {
        return (int)GhosttyVtNative.ghostty_formatter_format_alloc(formatter, (GhosttyAllocator*)allocator, out_ptr, out_len);
    }

    internal static int ghostty_key_encoder_new(nint allocator, nint* encoder)
    {
        return (int)GhosttyVtNative.ghostty_key_encoder_new((GhosttyAllocator*)allocator, encoder);
    }

    internal static void ghostty_key_encoder_free(nint encoder)
    {
        GhosttyVtNative.ghostty_key_encoder_free(encoder);
    }

    internal static int ghostty_key_encoder_set(nint encoder, int option, void* value)
    {
        return (int)GhosttyVtNative.ghostty_key_encoder_set(encoder, (GhosttyKeyEncoderOption)option, value);
    }

    internal static int ghostty_key_encoder_set_from_terminal(nint encoder, nint terminal)
    {
        return (int)GhosttyVtNative.ghostty_key_encoder_set_from_terminal(encoder, terminal);
    }

    internal static int ghostty_key_encoder_encode(nint encoder, nint key_event, byte* out_buf, nuint out_buf_size, nuint* out_len)
    {
        return (int)GhosttyVtNative.ghostty_key_encoder_encode(encoder, (GhosttyKeyEventImpl*)key_event, out_buf, out_buf_size, out_len);
    }

    internal static int ghostty_mouse_encoder_new(nint allocator, nint* encoder)
    {
        return (int)GhosttyVtNative.ghostty_mouse_encoder_new((GhosttyAllocator*)allocator, encoder);
    }

    internal static void ghostty_mouse_encoder_free(nint encoder)
    {
        GhosttyVtNative.ghostty_mouse_encoder_free(encoder);
    }

    internal static int ghostty_mouse_encoder_set(nint encoder, int option, void* value)
    {
        return (int)GhosttyVtNative.ghostty_mouse_encoder_set(encoder, (GhosttyMouseEncoderOption)option, value);
    }

    internal static int ghostty_mouse_encoder_set_from_terminal(nint encoder, nint terminal)
    {
        return (int)GhosttyVtNative.ghostty_mouse_encoder_set_from_terminal(encoder, terminal);
    }

    internal static int ghostty_mouse_encoder_reset(nint encoder)
    {
        return (int)GhosttyVtNative.ghostty_mouse_encoder_reset(encoder);
    }

    internal static int ghostty_mouse_encoder_encode(nint encoder, nint mouse_event, byte* out_buf, nuint out_buf_size, nuint* out_len)
    {
        return (int)GhosttyVtNative.ghostty_mouse_encoder_encode(encoder, (GhosttyMouseEventImpl*)mouse_event, out_buf, out_buf_size, out_len);
    }

    internal static int ghostty_mouse_event_new(nint allocator, nint* mouse_event)
    {
        return (int)GhosttyVtNative.ghostty_mouse_event_new((GhosttyAllocator*)allocator, (GhosttyMouseEventImpl**)mouse_event);
    }

    internal static void ghostty_mouse_event_free(nint mouse_event)
    {
        GhosttyVtNative.ghostty_mouse_event_free((GhosttyMouseEventImpl*)mouse_event);
    }

    internal static int ghostty_mouse_event_set_action(nint mouse_event, int action)
    {
        return (int)GhosttyVtNative.ghostty_mouse_event_set_action((GhosttyMouseEventImpl*)mouse_event, (GhosttyMouseAction)action);
    }

    internal static int ghostty_mouse_event_set_button(nint mouse_event, int button)
    {
        return (int)GhosttyVtNative.ghostty_mouse_event_set_button((GhosttyMouseEventImpl*)mouse_event, (GhosttyMouseButton)button);
    }

    internal static int ghostty_mouse_event_clear_button(nint mouse_event)
    {
        return (int)GhosttyVtNative.ghostty_mouse_event_clear_button((GhosttyMouseEventImpl*)mouse_event);
    }

    internal static int ghostty_mouse_event_set_mods(nint mouse_event, int mods)
    {
        return (int)GhosttyVtNative.ghostty_mouse_event_set_mods((GhosttyMouseEventImpl*)mouse_event, (ushort)mods);
    }

    internal static int ghostty_mouse_event_set_position(nint mouse_event, GhosttyMousePositionNative position)
    {
        return (int)GhosttyVtNative.ghostty_mouse_event_set_position((GhosttyMouseEventImpl*)mouse_event, *(GhosttyMousePosition*)&position);
    }

    internal static int ghostty_key_event_new(nint allocator, nint* key_event)
    {
        return (int)GhosttyVtNative.ghostty_key_event_new((GhosttyAllocator*)allocator, (GhosttyKeyEventImpl**)key_event);
    }

    internal static void ghostty_key_event_free(nint key_event)
    {
        GhosttyVtNative.ghostty_key_event_free((GhosttyKeyEventImpl*)key_event);
    }

    internal static int ghostty_key_event_set_action(nint key_event, int action)
    {
        return (int)GhosttyVtNative.ghostty_key_event_set_action((GhosttyKeyEventImpl*)key_event, (GhosttyKeyAction)action);
    }

    internal static int ghostty_key_event_set_key(nint key_event, int key)
    {
        return (int)GhosttyVtNative.ghostty_key_event_set_key((GhosttyKeyEventImpl*)key_event, (GhosttyKey)key);
    }

    internal static int ghostty_key_event_set_mods(nint key_event, ushort mods)
    {
        return (int)GhosttyVtNative.ghostty_key_event_set_mods((GhosttyKeyEventImpl*)key_event, mods);
    }

    internal static int ghostty_key_event_set_utf8(nint key_event, byte* utf8, nuint len)
    {
        var value = new GhosttyString { ptr = utf8, len = len };
        return (int)GhosttyVtNative.ghostty_key_event_set_utf8((GhosttyKeyEventImpl*)key_event, value);
    }

    internal static int ghostty_key_event_set_win32(nint key_event, GhosttyKeyEventWin32 win32)
    {
        return (int)GhosttyVtNative.ghostty_key_event_set_win32((GhosttyKeyEventImpl*)key_event, win32);
    }

    internal static GhosttyKeyEventWin32 ghostty_key_event_get_win32(nint key_event)
    {
        return GhosttyVtNative.ghostty_key_event_get_win32((GhosttyKeyEventImpl*)key_event);
    }

    internal static int ghostty_osc_new(nint allocator, nint* parser)
    {
        return (int)GhosttyVtNative.ghostty_osc_new((GhosttyAllocator*)allocator, parser);
    }

    internal static void ghostty_osc_free(nint parser)
    {
        GhosttyVtNative.ghostty_osc_free(parser);
    }

    internal static void ghostty_osc_reset(nint parser)
    {
        GhosttyVtNative.ghostty_osc_reset(parser);
    }

    internal static void ghostty_osc_next(nint parser, byte b)
    {
        GhosttyVtNative.ghostty_osc_next(parser, b);
    }

    internal static nint ghostty_osc_end(nint parser, byte terminator)
    {
        return (nint)GhosttyVtNative.ghostty_osc_end(parser, terminator);
    }

    internal static int ghostty_osc_command_type(nint command)
    {
        return (int)GhosttyVtNative.ghostty_osc_command_type((GhosttyOscCommandImpl*)command);
    }

    internal static int ghostty_osc_command_data(nint command, int data, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_osc_command_data((GhosttyOscCommandImpl*)command, (GhosttyOscCommandData)data, @out);
    }

    internal static int ghostty_sgr_new(nint allocator, nint* parser)
    {
        return (int)GhosttyVtNative.ghostty_sgr_new((GhosttyAllocator*)allocator, parser);
    }

    internal static void ghostty_sgr_free(nint parser)
    {
        GhosttyVtNative.ghostty_sgr_free(parser);
    }

    internal static void ghostty_sgr_reset(nint parser)
    {
        GhosttyVtNative.ghostty_sgr_reset(parser);
    }

    internal static int ghostty_sgr_set_params(nint parser, ushort* parameters, byte* separators, nuint len)
    {
        return (int)GhosttyVtNative.ghostty_sgr_set_params(parser, parameters, (sbyte*)separators, len);
    }

    internal static bool ghostty_sgr_next(nint parser, void* attr)
    {
        return GhosttyVtNative.ghostty_sgr_next(parser, (GhosttySgrAttribute*)attr) != 0;
    }

    internal static int ghostty_kitty_graphics_get(nint kitty, int data, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_kitty_graphics_get(kitty, (GhosttyKittyGraphicsData)data, @out);
    }

    internal static nint ghostty_kitty_graphics_image(nint kitty, uint image_id)
    {
        return GhosttyVtNative.ghostty_kitty_graphics_image(kitty, image_id);
    }

    internal static int ghostty_kitty_graphics_image_get(nint image, int data, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_kitty_graphics_image_get(image, (GhosttyKittyGraphicsImageData)data, @out);
    }

    internal static int ghostty_kitty_graphics_placement_iterator_new(nint allocator, nint* iter)
    {
        return (int)GhosttyVtNative.ghostty_kitty_graphics_placement_iterator_new((GhosttyAllocator*)allocator, iter);
    }

    internal static void ghostty_kitty_graphics_placement_iterator_free(nint iter)
    {
        GhosttyVtNative.ghostty_kitty_graphics_placement_iterator_free(iter);
    }

    internal static int ghostty_kitty_graphics_placement_iterator_set(nint iter, int option, void* value)
    {
        return (int)GhosttyVtNative.ghostty_kitty_graphics_placement_iterator_set(iter, (GhosttyKittyGraphicsPlacementIteratorOption)option, value);
    }

    internal static bool ghostty_kitty_graphics_placement_next(nint iter)
    {
        return GhosttyVtNative.ghostty_kitty_graphics_placement_next(iter) != 0;
    }

    internal static int ghostty_kitty_graphics_placement_get(nint placement, int data, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_kitty_graphics_placement_get(placement, (GhosttyKittyGraphicsPlacementData)data, @out);
    }

    internal static int ghostty_kitty_graphics_placement_render_info(nint placement, nint image, nint terminal, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_kitty_graphics_placement_render_info(placement, image, terminal, (GhosttyKittyGraphicsPlacementRenderInfo*)@out);
    }

    internal static int ghostty_kitty_graphics_placement_rect(nint placement, nint image, nint terminal, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_kitty_graphics_placement_rect(placement, image, terminal, (GhosttySelection*)@out);
    }

    internal static int ghostty_kitty_graphics_placement_pixel_size(nint placement, nint image, nint terminal, uint* width, uint* height)
    {
        return (int)GhosttyVtNative.ghostty_kitty_graphics_placement_pixel_size(placement, image, terminal, width, height);
    }

    internal static int ghostty_kitty_graphics_placement_grid_size(nint placement, nint image, nint terminal, uint* cols, uint* rows)
    {
        return (int)GhosttyVtNative.ghostty_kitty_graphics_placement_grid_size(placement, image, terminal, cols, rows);
    }

    internal static int ghostty_kitty_graphics_placement_viewport_pos(nint placement, nint image, nint terminal, int* col, int* row)
    {
        return (int)GhosttyVtNative.ghostty_kitty_graphics_placement_viewport_pos(placement, image, terminal, col, row);
    }

    internal static int ghostty_kitty_graphics_placement_source_rect(nint placement, nint image, uint* x, uint* y, uint* width, uint* height)
    {
        return (int)GhosttyVtNative.ghostty_kitty_graphics_placement_source_rect(placement, image, x, y, width, height);
    }

    internal static int ghostty_sys_set(int option, void* value)
    {
        return (int)GhosttyVtNative.ghostty_sys_set((GhosttySysOption)option, value);
    }

    internal static int ghostty_grid_ref_cell(void* gridRef, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_grid_ref_cell((GhosttyGridRef*)gridRef, (nuint*)@out);
    }

    internal static int ghostty_grid_ref_row(void* gridRef, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_grid_ref_row((GhosttyGridRef*)gridRef, (nuint*)@out);
    }

    internal static int ghostty_grid_ref_graphemes(void* gridRef, uint* buf, nuint buf_len, nuint* out_len)
    {
        return (int)GhosttyVtNative.ghostty_grid_ref_graphemes((GhosttyGridRef*)gridRef, buf, buf_len, out_len);
    }

    internal static int ghostty_grid_ref_style(void* gridRef, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_grid_ref_style((GhosttyGridRef*)gridRef, (GhosttyStyle*)@out);
    }

    internal static int ghostty_build_info(int data, void* @out)
    {
        return (int)GhosttyVtNative.ghostty_build_info((GhosttyBuildInfo)data, @out);
    }

    internal static byte* ghostty_type_json()
    {
        return (byte*)GhosttyVtNative.ghostty_type_json();
    }

    internal static byte* ghostty_alloc(nint allocator, nuint len)
    {
        return GhosttyVtNative.ghostty_alloc((GhosttyAllocator*)allocator, len);
    }

    internal static void ghostty_free(nint allocator, byte* ptr, nuint len)
    {
        GhosttyVtNative.ghostty_free((GhosttyAllocator*)allocator, ptr, len);
    }

    internal static int ghostty_focus_encode(int @event, byte* buf, nuint buf_len, nuint* out_written)
    {
        return (int)GhosttyVtNative.ghostty_focus_encode((GhosttyFocusEvent)@event, buf, buf_len, out_written);
    }

    internal static bool ghostty_paste_is_safe(byte* data, nuint len)
    {
        return GhosttyVtNative.ghostty_paste_is_safe((sbyte*)data, len) != 0;
    }

    internal static int ghostty_paste_encode(byte* data, nuint data_len, bool bracketed, byte* buf, nuint buf_len, nuint* out_written)
    {
        return (int)GhosttyVtNative.ghostty_paste_encode((sbyte*)data, data_len, (byte)(bracketed ? 1 : 0), buf, buf_len, out_written);
    }

    internal static int ghostty_size_report_encode(int style, GhosttySizeReportSizeNative* size, byte* buf, nuint buf_len, nuint* out_written)
    {
        return (int)GhosttyVtNative.ghostty_size_report_encode((GhosttySizeReportStyle)style, (GhosttySizeReportSize*)size, buf, buf_len, out_written);
    }

}
