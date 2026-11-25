import { CloseRounded } from '@mui/icons-material';
import {
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  IconButton,
  Typography,
} from '@mui/material';

import { themeTokens } from '../../../theme/tokens';
import { NewsItemMeta, NewsStateNote } from './NewsItemMeta';
import { sourceMeta } from './newsLabels';
import { NewsCover } from './NewsCover';
import type { NewsArticle } from '../types';

interface ArticleDialogProps {
  article: NewsArticle | null;
  onClose: () => void;
}

export function ArticleDialog({ article, onClose }: ArticleDialogProps) {
  return (
    <Dialog
      open={Boolean(article)}
      onClose={onClose}
      fullWidth
      maxWidth="sm"
      aria-labelledby="article-dialog-title"
    >
      {article && (
        <>
          <Box sx={{ position: 'relative' }}>
            <NewsCover
              scene={article.scene}
              src={article.coverImage}
              alt={article.coverAlt}
              height={200}
              loading="eager"
            />

            <IconButton
              aria-label="Close article"
              onClick={onClose}
              sx={{
                position: 'absolute',
                top: 10,
                right: 10,
                backgroundColor: 'var(--panel-bg)',
                '&:hover': { backgroundColor: 'var(--text-inverse)' },
              }}
            >
              <CloseRounded />
            </IconButton>
          </Box>

          <DialogContent sx={{ px: { xs: 2.5, sm: 3.5 }, pt: 2.5 }}>
            <NewsItemMeta article={article} />

            <Typography
              id="article-dialog-title"
              component="h2"
              sx={{
                mt: 1,
                color: themeTokens.color.ink[950],
                fontSize: '1.4rem',
                fontWeight: 750,
                lineHeight: 1.25,
              }}
            >
              {article.title}
            </Typography>

            <NewsStateNote article={article} />

            {article.body.map((paragraph) => (
              <Typography
                key={paragraph}
                sx={{
                  mt: 1.5,
                  color: themeTokens.color.ink[800],
                  fontSize: '0.94rem',
                  lineHeight: 1.65,
                }}
              >
                {paragraph}
              </Typography>
            ))}

            <Typography
              sx={{
                mt: 2.5,
                color: themeTokens.color.ink[600],
                fontSize: '0.8rem',
                fontWeight: 650,
              }}
            >
              Source: {sourceMeta[article.source].label}
            </Typography>
          </DialogContent>

          <DialogActions sx={{ px: 3, pb: 2 }}>
            <Button onClick={onClose}>Close</Button>
          </DialogActions>
        </>
      )}
    </Dialog>
  );
}
