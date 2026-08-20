-- ============================================================
-- Migration 006 - Darken PURPLE for white text contrast
-- ============================================================

UPDATE rating
SET color_code = '#6F42C1'
WHERE UPPER(rating_name) = 'PURPLE';
