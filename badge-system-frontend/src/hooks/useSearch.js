import { useState, useMemo } from 'react';

/**
 * Custom hook for searching/filtering items
 *
 * @param {Array} items - Array of items to search
 * @param {Array} searchFields - Array of field names to search in
 * @returns {Object} { filtered, searchTerm, setSearchTerm, clearSearch }
 */
export function useSearch(items, searchFields = []) {
    const [searchTerm, setSearchTerm] = useState('');

    const filtered = useMemo(() => {
        if (!items) return [];
        if (!searchTerm.trim()) return items;

        const lowerSearchTerm = searchTerm.toLowerCase();

        return items.filter(item => {
            // If no search fields specified, search all string properties
            if (searchFields.length === 0) {
                return Object.values(item).some(value =>
                    value &&
                    typeof value === 'string' &&
                    value.toLowerCase().includes(lowerSearchTerm)
                );
            }

            // Search specified fields
            return searchFields.some(field => {
                const value = getNestedValue(item, field);
                return value &&
                       typeof value === 'string' &&
                       value.toLowerCase().includes(lowerSearchTerm);
            });
        });
    }, [items, searchTerm, searchFields]);

    const clearSearch = () => setSearchTerm('');

    return {
        filtered,
        searchTerm,
        setSearchTerm,
        clearSearch
    };
}

/**
 * Get nested object property value by dot notation
 * e.g., 'user.name' => obj.user.name
 */
function getNestedValue(obj, path) {
    return path.split('.').reduce((current, prop) => current?.[prop], obj);
}
